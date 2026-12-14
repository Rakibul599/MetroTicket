using log4net;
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

        [HttpGet("/")]
        public async Task<IActionResult> Index()
        {
            ViewBag.MinimumFare = _minimumFare;
            ViewBag.PerKmRate = _perKmRate;

            try
            {
                var stations = await _stationService.GetAllStationsAsync();
                _logger.Info($"Loaded {stations.Count} stations for Index page.");
                //throw new Exception("Unwanted Exception");
                return View(stations);
        }
            catch (Exception ex)
            {
                _logger.Error("Failed to load stations for Index page.", ex);
                ViewBag.ErrorMessage = "Failed to load stations. Please try again later.";
                return View(new List<Station>());
            }
}

    }
}
