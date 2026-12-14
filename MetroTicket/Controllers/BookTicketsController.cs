using log4net;
using MetroTicket.DTOs;
using MetroTicket.Services;
using Microsoft.AspNetCore.Mvc;

namespace MetroTicket.Controllers
{
    public class BookTicketsController : Controller
    {
        
        private static readonly ILog _logger = LogManager.GetLogger(typeof(BookTicketsController));
        private readonly IBookTicketService _bookTicketService;

        public BookTicketsController(IBookTicketService bookTicketService)
        {
            _bookTicketService = bookTicketService;
        }

        [HttpPost("/BookTickets/Book")]
        public async Task<IActionResult> Book([FromBody] BookTicketRequest? request)
        {
            if (request == null || !ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Invalid booking request data.";

                _logger.Warn($"Invalid ticket booking request payload: {firstError}");
                return BadRequest(new { message = firstError });
            }

            var response = await _bookTicketService.BookTicketAsync(request);
            _logger.Info($"Ticket booked successfully. TicketCode={response.TicketCode}, OriginStationId={response.OriginStationId}, DestinationStationId={response.DestinationStationId}, FareAmount={response.FareAmount}, PaymentMethod={response.PaymentMethod}");
            return Json(response);
        }
    }
}
