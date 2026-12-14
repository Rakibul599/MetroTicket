using log4net;
using MetroTicket.Controllers;
using MetroTicket.DTOs;
using MetroTicket.Enums;
using MetroTicket.Models;
using MetroTicket.Repositories;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;

namespace MetroTicket.Services
{
    public interface IBookTicketService
    {
        Task<BookTicketResponse> BookTicketAsync(BookTicketRequest request);
    }
    public class BookTicketService : IBookTicketService
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(BookTicketsController));
        private const int MaxCodeAttempts = 20;
        private const string TicketCodeChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        private readonly IBookTicketRepository _bookTicketRepository;
        private readonly IStationRepository _stationRepository;
        private readonly decimal _minimumFare;
        private readonly decimal _perKmRate;

        public BookTicketService(
            IBookTicketRepository bookTicketRepository,
            IStationRepository stationRepository,
            IConfiguration configuration)
        {
            _bookTicketRepository = bookTicketRepository;
            _stationRepository = stationRepository;
            _minimumFare = configuration.GetValue<decimal?>("FareSettings:MinimumFare") ?? 20m;
            _perKmRate = configuration.GetValue<decimal?>("FareSettings:PerKmRate") ?? 5m;
        }

        public async Task<BookTicketResponse> BookTicketAsync(BookTicketRequest request)
        {
            if (request.OriginStationId == request.DestinationStationId)
            {
                throw new ArgumentException("Origin and destination stations cannot be the same.");
            }

            if (!Enum.IsDefined(typeof(PaymentMethod), request.PaymentMethod))
            {
                throw new ArgumentException("Invalid payment method.");
            }

            var originStation = await _stationRepository.GetStationByIdAsync(request.OriginStationId)
                ?? throw new ArgumentException("Origin station was not found.");

            var destinationStation = await _stationRepository.GetStationByIdAsync(request.DestinationStationId)
                ?? throw new ArgumentException("Destination station was not found.");

            var calculatedFare = CalculateFare(originStation.DistanceKm, destinationStation.DistanceKm);
            if (calculatedFare <= 0)
            {
                throw new ArgumentException("Unable to calculate fare amount.");
            }

            BookTicket? created = null;
            for (var attempt = 0; attempt < MaxCodeAttempts; attempt++)
            {
                var ticket = new BookTicket
                {
                    TicketCode = GenerateTicketCode(),
                    OriginStationId = originStation.Id,
                    DestinationStationId = destinationStation.Id,
                    FareAmount = calculatedFare,
                    PaymentMethod = request.PaymentMethod
                };

                try
                {
                    created = await _bookTicketRepository.CreateAsync(ticket);
                    break;
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601) 
                {
                    // Retry if a generated ticketCode collides with an existing unique code.
                    _logger.Warn($"Duplicate TicketCode '{ticket.TicketCode}' collided on attempt {attempt + 1}/{MaxCodeAttempts} (SQL Error: {ex.Number}). Retrying...");
                }
            }

            if (created == null)
            {
                throw new InvalidOperationException("Failed to generate a unique ticket code. Please try again.");
            }

            return new BookTicketResponse
            {
                Id = created.Id,
                TicketCode = created.TicketCode,
                OriginStationId = created.OriginStationId,
                OriginStationNameBn = originStation.NameBn,
                DestinationStationId = created.DestinationStationId,
                DestinationStationNameBn = destinationStation.NameBn,
                FareAmount = created.FareAmount,
                PaymentMethod = created.PaymentMethod,
                CreationTime = created.CreationTime,
                Message = "পেমেন্ট সফল হয়েছে। আপনার টিকিট তৈরি হয়েছে।"
            };
        }

        private int CalculateFare(decimal originDistanceKm, decimal destinationDistanceKm)
        {
            var absKm = Math.Abs(destinationDistanceKm - originDistanceKm);
            if (absKm <= 0m) return 0;

            var rawFare = _minimumFare + (absKm * _perKmRate);
            return (int)(Math.Ceiling(rawFare / 10m) * 10m);
        }

        private static string GenerateTicketCode()
        {
            var bdTime = DateTime.UtcNow.AddHours(6);
            var epoch = new DateTime(2026, 1, 1);
            var totalMinutes = (long)(bdTime - epoch).TotalMinutes;

            Span<char> code = stackalloc char[6];

            for (var i = 3; i >= 0; i--)
            {
                code[i] = TicketCodeChars[(int)(totalMinutes % TicketCodeChars.Length)];
                totalMinutes /= TicketCodeChars.Length;
            }

            code[4] = TicketCodeChars[RandomNumberGenerator.GetInt32(TicketCodeChars.Length)];
            code[5] = TicketCodeChars[RandomNumberGenerator.GetInt32(TicketCodeChars.Length)];

            return $"MRT-{code}";
        }
    }
}
