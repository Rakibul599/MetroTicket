using MetroTicket.Models;
using MetroTicket.Services;
using Microsoft.AspNetCore.Mvc;
namespace MetroTicket.Controllers
{
    public class StationsController : Controller
    {
        private readonly IStationService _stationService;

        public StationsController(IStationService stationService)
        {
            _stationService = stationService;
        }

        public async Task<IActionResult> Index()
        {
            var stations = await _stationService.GetAllStationsAsync();
            return View(stations);
        }

    }
}
