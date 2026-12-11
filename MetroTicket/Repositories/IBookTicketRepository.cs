using MetroTicket.Models;

namespace MetroTicket.Repositories
{
    public interface IBookTicketRepository
    {
        Task<BookTicket> CreateAsync(BookTicket ticket);
    }
}
