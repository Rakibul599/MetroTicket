using MetroTicket.Models;
using MetroTicket.Repositories;

namespace MetroTicket.Services
{
    public interface IStationService
    {
        Task<List<Station>> GetAllStationsAsync();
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
    }
}
