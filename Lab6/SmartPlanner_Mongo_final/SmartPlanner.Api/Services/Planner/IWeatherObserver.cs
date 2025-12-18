using SmartPlanner.Api.Domain.Models;

namespace SmartPlanner.Api.Services.Planner;

public interface IWeatherObserver
{
    Task Update(WeatherRecord newWeather);
}
