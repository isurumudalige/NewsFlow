using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using NewsFlow.Models;
using System.Text.Json;

namespace NewsFlow.Views.ViewComponents
{
    public class NameDayViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public NameDayViewComponent(
            IHttpClientFactory httpClientFactory,
            IMemoryCache cache)
        {
            _httpClient = httpClientFactory.CreateClient();
            _cache = cache;

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/130.0 Safari/537.36");
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            try
            {
                // Check cache first
                if (_cache.TryGetValue("NameDay", out string cachedNameDay))
                {
                    return View("Default", cachedNameDay);
                }

                var response = await _httpClient.GetAsync(
                    "https://sholiday.faboul.se/dagar/v2.1");

                var json = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Status: {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    return View("Default", "Unavailable");
                }

                var dagar = JsonSerializer.Deserialize<NameDay>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (dagar?.dagar == null || !dagar.dagar.Any())
                {
                    return View("Default", "Unavailable");
                }

                var nameDay = string.Join(
                    ", ",
                    dagar.dagar[0].namnsdag ?? new List<string>());

                // Cache for 24 hours
                _cache.Set(
                    "NameDay",
                    nameDay,
                    TimeSpan.FromHours(24));

                return View("Default", nameDay);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");

                // Try returning cached value if available
                if (_cache.TryGetValue("NameDay", out string cachedNameDay))
                {
                    return View("Default", cachedNameDay);
                }

                return View("Default", "Unavailable");
            }
        }
    }
}