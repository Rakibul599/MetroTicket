using MetroTicket.Models;

namespace MetroTicket.Repositories
{
    public interface IStationRepository
    {
        Task<List<Station>> GetAllStation();
        Task<Station?> GetStationByIdAsync(int id);
        Task<Station> CreateAsync(Station station);
    }
}
