using Microsoft.AspNetCore.Mvc;
using NewsFlow.Interfaces;

namespace NewsFlow.Controllers
{
    public class WeatherController : Controller
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> History(string city, int days =7)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                city = "Linkoping";
            }


            var weatherData = await _weatherService.GetHistoryAsync(city);

            var filteredData = weatherData
                .Where(x => x.Date >= DateTime.Now.AddDays(-days))
                .OrderByDescending(x => x.Date)
                .ToList();

            Console.WriteLine($"Controller Count = {filteredData.Count}");

            return View(filteredData);
        }


        public async Task<IActionResult> Graph(string city, int days = 7)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                city = "Linkoping";
            }
            
            var weatherData = await _weatherService.GetHistoryAsync(city);

            var filteredData = weatherData
               .Where(x => x.Date >= DateTime.Now.AddDays(-days))
               .OrderBy(x => x.Date)
               .ToList();

            return View(filteredData);
        }
    }
}
