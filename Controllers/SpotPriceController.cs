using Microsoft.AspNetCore.Mvc;
using NewsFlow.Interfaces;

namespace NewsFlow.Controllers
{
    public class SpotPriceController : Controller
    {
        private readonly ISpotPriceService _spotPriceService;

        public SpotPriceController(ISpotPriceService spotPriceService)
        {
            _spotPriceService = spotPriceService;
        }

        public async Task<IActionResult> Index(string zone = "SE3")
        {
            var spotPrice = await _spotPriceService.GetSpotPriceAsync(DateTime.UtcNow);

            ViewBag.SelectedZone = zone;
            return View(spotPrice);
        }
    }
}
