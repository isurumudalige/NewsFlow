using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using System.Text.Json;

namespace NewsFlow.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _configuration;

        public WeatherService(HttpClient http, IConfiguration configuration)
        {
            _http = http;
            _configuration = configuration;
        }
        public async Task<WeatherForecast?> GetWeatherAsync(string city, string lang)
        {

            try
            {
                var encodedCity = Uri.EscapeDataString(city);
                var url = $"https://weatherapi.dreammaker-it.se/forecast?city={encodedCity}&lang={lang}";

                var json = await _http.GetStringAsync(url);

                return JsonSerializer.Deserialize<WeatherForecast>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (Exception ex)
            {
                // Log the error 
                Console.WriteLine($"Weather API failed: {ex.Message}");

                // Return null instead of crashing
                return null;
            }

        }




        public async Task<List<WeatherForecastEntity>> GetHistoryAsync(string city)
        {
            var tableClient = new TableClient(
                _configuration["AzureStorage:ConnectionString"],
                "WeatherHistory");

            var history = new List<WeatherForecastEntity>();

            //await foreach (var entity in tableClient.QueryAsync<WeatherForecastEntity>(
            //    x => x.City == city))
            //{
            //    history.Add(entity);
            //}



            await foreach (var entity in tableClient.QueryAsync<WeatherForecastEntity>())
            {
                history.Add(entity);
            }


            return history
                .OrderBy(x => x.Date)
                .ToList();
        }













    }
}
