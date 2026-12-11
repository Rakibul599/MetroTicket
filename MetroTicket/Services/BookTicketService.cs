using System.Security.Cryptography;
using MetroTicket.DTOs;
using MetroTicket.Enums;
using MetroTicket.Models;
using MetroTicket.Options;
using MetroTicket.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace MetroTicket.Services
{
    public class BookTicketService : IBookTicketService
    {
        private const int MaxCodeAttempts = 5;
        private const string TicketCodeChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        private readonly IBookTicketRepository _bookTicketRepository;
        private readonly IStationRepository _stationRepository;
        private readonly FareSettings _fareSettings;

        public BookTicketService(
            IBookTicketRepository bookTicketRepository,
            IStationRepository stationRepository,
            IOptions<FareSettings> fareSettings)
        {
            _bookTicketRepository = bookTicketRepository;
            _stationRepository = stationRepository;
            _fareSettings = fareSettings.Value;
        }

        public async Task<BookTicketResponse> BookTicketAsync(BookTicketRequest request)
        {
            if (request.OriginStationId == request.DestinationStationId)
            {
                throw new ArgumentException("যাত্রা শুরু এবং গন্তব্য স্টেশন একই হতে পারবে না।");
            }

            if (!Enum.IsDefined(typeof(PaymentMethod), request.PaymentMethod))
            {
                throw new ArgumentException("অবৈধ পেমেন্ট মাধ্যম।");
            }

            var originStation = await _stationRepository.GetStationByIdAsync(request.OriginStationId)
                ?? throw new ArgumentException("যাত্রা শুরুর স্টেশন পাওয়া যায়নি।");

            var destinationStation = await _stationRepository.GetStationByIdAsync(request.DestinationStationId)
                ?? throw new ArgumentException("গন্তব্য স্টেশন পাওয়া যায়নি।");

            var calculatedFare = CalculateFare(originStation.DistanceKm, destinationStation.DistanceKm);
            if (calculatedFare <= 0)
            {
                throw new ArgumentException("ভাড়া হিসাব করা যায়নি।");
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
                catch (SqlException ex) when ((ex.Number == 2627 || ex.Number == 2601) && attempt < MaxCodeAttempts - 1)
                {
                    // Retry if a generated ticketCode collides with an existing unique code.
                }
            }

            if (created == null)
            {
                throw new InvalidOperationException("টিকিট কোড তৈরি করতে সমস্যা হয়েছে। অনুগ্রহ করে আবার চেষ্টা করুন।");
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

            var rawFare = _fareSettings.MinimumFare + (absKm * _fareSettings.PerKmRate);
            return (int)(Math.Ceiling(rawFare / 10m) * 10m);
        }

        private static string GenerateTicketCode()
        {
            Span<char> suffix = stackalloc char[6];
            for (var i = 0; i < suffix.Length; i++)
            {
                suffix[i] = TicketCodeChars[RandomNumberGenerator.GetInt32(TicketCodeChars.Length)];
            }

            return $"MRT-{suffix}";
        }
    }
}
