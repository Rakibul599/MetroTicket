using MetroTicket.DTOs;
using MetroTicket.Services;
using Microsoft.AspNetCore.Mvc;

namespace MetroTicket.Controllers
{
    public class BookTicketsController : Controller
    {
        private readonly IBookTicketService _bookTicketService;

        public BookTicketsController(IBookTicketService bookTicketService)
        {
            _bookTicketService = bookTicketService;
        }

        [HttpPost]
        public async Task<IActionResult> Book([FromBody] BookTicketRequest? request)
        {
            if (request == null || !ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "সঠিক তথ্য দিন।";

                return BadRequest(new { message = firstError });
            }

            try
            {
                var response = await _bookTicketService.BookTicketAsync(request);
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "টিকিট বুকিং সম্পন্ন করা যায়নি। আবার চেষ্টা করুন।" });
            }
        }
    }
}
