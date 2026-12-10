using MetroTicket.Models;
namespace MetroTicket.Services
{
    public interface IStationService
    {
        Task<List<Station>> GetAllStationsAsync();
    }
}
