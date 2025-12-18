using SmartPlanner.Api.Domain.Models;

namespace SmartPlanner.Api.Services.Weather;

public interface IWeatherApiClient
{
    Task<WeatherRecord> GetCurrentWeatherAsync(string location);
}
