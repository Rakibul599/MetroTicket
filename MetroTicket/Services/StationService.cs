using MetroTicket.DTOs;
using MetroTicket.Models;
using MetroTicket.Repositories;
using Microsoft.Data.SqlClient;

namespace MetroTicket.Services
{
    public class StationService : IStationService
    {
        private readonly IStationRepository _stationRepository;

        public StationService(IStationRepository stationRepository)
        {
            _stationRepository = stationRepository;
        }

        public Task<List<Station>> GetAllStationsAsync()
        {
            return _stationRepository.GetAllStation();
        }

        public async Task<Station> CreateStationAsync(CreateStationRequest request)
        {
            var nameEn = request.NameEn.Trim();
            var nameBn = request.NameBn.Trim();

            if (string.IsNullOrWhiteSpace(nameEn) || string.IsNullOrWhiteSpace(nameBn))
            {
                throw new ArgumentException("Station English and Bangla names are required.");
            }

            var station = new Station
            {
                NameEn = nameEn,
                NameBn = nameBn,
                DistanceKm = Math.Round(request.DistanceKm, 2, MidpointRounding.AwayFromZero),
                Status = request.Status
            };

            try
            {
                return await _stationRepository.CreateAsync(station);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new InvalidOperationException($"A station with distance {station.DistanceKm} km already exists.");
            }
        }
    }
}
