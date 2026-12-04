using Microsoft.AspNetCore.Mvc;
using NewsFlow.Models;

namespace NewsFlow.Interfaces
{
    public interface IWeatherService
    {
        Task<WeatherForecast?> GetWeatherAsync(string city, string lang);
        Task<List<WeatherForecastEntity>> GetHistoryAsync(string city);
    }
}
