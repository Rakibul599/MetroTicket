using log4net;
using MetroTicket.DTOs;
using MetroTicket.Models;
using MetroTicket.Services;
using Microsoft.AspNetCore.Mvc;

namespace MetroTicket.Controllers
{
    public class StationsController : Controller
    {
        private static readonly ILog _logger = LogManager.GetLogger(typeof(StationsController));
        private readonly IStationService _stationService;
        private readonly decimal _minimumFare;
        private readonly decimal _perKmRate;

        public StationsController(
            IStationService stationService,
            IConfiguration configuration)
        {
            _stationService = stationService;
            _minimumFare = configuration.GetValue<decimal?>("FareSettings:MinimumFare") ?? 20m;
            _perKmRate = configuration.GetValue<decimal?>("FareSettings:PerKmRate") ?? 5m;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.MinimumFare = _minimumFare;
            ViewBag.PerKmRate = _perKmRate;

            try
            {
                var stations = await _stationService.GetAllStationsAsync();
                _logger.Info($"Loaded {stations.Count} stations for Index page.");
                throw new Exception("Unwanted Exception");
                return View(stations);
            }
            catch (Exception ex)
            {
                _logger.Error("Failed to load stations for Index page.", ex);
                ViewBag.ErrorMessage = "Failed to load stations. Please try again later.";
                return View(new List<Station>());
            }
        }

        [HttpGet("/api/stations")]
        public async Task<IActionResult> GetAll()
        {
            var stations = await _stationService.GetAllStationsAsync();
            _logger.Info($"GET /api/stations returned {stations.Count} stations.");
            return Ok(stations);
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

                _logger.Warn($"Invalid station create payload: {firstError}");
                return BadRequest(new { message = firstError });
            }

            var created = await _stationService.CreateStationAsync(request);
            _logger.Info($"Station created. Id={created.Id}, NameEn={created.NameEn}, DistanceKm={created.DistanceKm}");
            return Created($"/api/stations/{created.Id}", created);
        }

    }
}
