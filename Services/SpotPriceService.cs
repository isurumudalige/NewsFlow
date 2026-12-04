using NewsFlow.Interfaces;
using NewsFlow.Models;
using System.Text.Json;


namespace NewsFlow.Services
{
    public class SpotPriceService : ISpotPriceService
    {
        private readonly HttpClient _httpClient;

        public SpotPriceService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<SpotPrice?> GetSpotPriceAsync(DateTime Date)
        {


             var dateStr = Date.ToString("yyyy-MM-dd");
            var url = $"https://mgrey.se/espot?format=json&date={dateStr}";

            
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<SpotPrice>(json, options);
        }
    }
}
