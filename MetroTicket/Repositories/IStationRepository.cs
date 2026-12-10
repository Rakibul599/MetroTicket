using MetroTicket.Models;

namespace MetroTicket.Repositories
{
    public interface IStationRepository
    {
        Task<List<Station>> GetAllStation();
    }
}
