using System.Diagnostics;
using MapsWebApp.Models;
using MapsWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace MapsWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly GoogleMapsService _mapsService;
        private readonly IConfiguration _configuration;

        public HomeController(GoogleMapsService mapsService, IConfiguration configuration)
        {
            _mapsService = mapsService;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ShowMap(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                ViewBag.Error = "Please enter an address.";
                return View("Index");
            }

            var coords = await _mapsService.GeocodeAsync(address);
            if (coords == null)
            {
                ViewBag.Error = "Address not found or API error.";
                return View("Index");
            }

            ViewBag.Latitude = coords.Value.lat;
            ViewBag.Longitude = coords.Value.lng;
            ViewBag.Address = address;
            ViewBag.ApiKey = _configuration["GoogleMaps:ApiKey"];

            return View("Map");
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
