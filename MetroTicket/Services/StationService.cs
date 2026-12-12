using MetroTicket.DTOs;
using MetroTicket.Models;
using MetroTicket.Repositories;

namespace MetroTicket.Services
{
    public interface IStationService
    {
        Task<List<Station>> GetAllStationsAsync();
        Task<Station> CreateStationAsync(CreateStationRequest request);
    }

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

            var distanceKm = Math.Round(request.DistanceKm, 2, MidpointRounding.AwayFromZero);

            if (await _stationRepository.ExistsByDistanceKmAsync(distanceKm))
            {
                throw new InvalidOperationException($"A station with distance {distanceKm} km already exists.");
            }

            var station = new Station
            {
                NameEn = nameEn,
                NameBn = nameBn,
                DistanceKm = distanceKm,
                Status = request.Status
            };

            return await _stationRepository.CreateAsync(station);
        }
    }
}
