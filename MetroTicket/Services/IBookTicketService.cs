using MetroTicket.DTOs;

namespace MetroTicket.Services
{
    public interface IBookTicketService
    {
        Task<BookTicketResponse> BookTicketAsync(BookTicketRequest request);
    }
}
