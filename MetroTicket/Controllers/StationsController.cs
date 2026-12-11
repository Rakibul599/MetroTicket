using MetroTicket.DTOs;
using MetroTicket.Models;
using MetroTicket.Options;
using MetroTicket.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace MetroTicket.Controllers
{
    public class StationsController : Controller
    {
        private readonly IStationService _stationService;
        private readonly FareSettings _fareSettings;
        private readonly ILogger<StationsController> _logger;

        public StationsController(
            IStationService stationService,
            IOptions<FareSettings> fareSettings,
            ILogger<StationsController> logger)
        {
            _stationService = stationService;
            _fareSettings = fareSettings.Value;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.MinimumFare = _fareSettings.MinimumFare;
            ViewBag.PerKmRate = _fareSettings.PerKmRate;

            try
            {
                var stations = await _stationService.GetAllStationsAsync();
                return View(stations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load stations for Index page.");
                ViewBag.ErrorMessage = "স্টেশনের তথ্য লোড করা যায়নি। অনুগ্রহ করে কিছুক্ষণ পর আবার চেষ্টা করুন।";
                return View(new List<Station>());
            }
        }

        [HttpGet("/api/stations")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var stations = await _stationService.GetAllStationsAsync();
                return Ok(stations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load stations via GET /api/stations.");
                return StatusCode(500, new { message = "Failed to load stations." });
            }
        }

        [HttpPost("/api/stations")]
        public async Task<IActionResult> Create([FromBody] CreateStationRequest? request)
        {
            if (request == null || !ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Invalid station data.";

                return BadRequest(new { message = firstError });
            }

            try
            {
                var created = await _stationService.CreateStationAsync(request);
                return Created($"/api/stations/{created.Id}", created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create station via POST /api/stations.");
                return StatusCode(500, new { message = "Failed to create station." });
            }
        }

    }
}
