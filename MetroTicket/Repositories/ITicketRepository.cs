using MetroTicket.DTOs;
using MetroTicket.Models;

namespace MetroTicket.Services;

public interface ITicketService
{
    Task<BookTicketResponse> BookTicketAsync(BookTicketRequest request);
}