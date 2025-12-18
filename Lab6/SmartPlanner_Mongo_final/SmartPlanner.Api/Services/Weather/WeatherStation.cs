using Microsoft.Extensions.Logging;
using SmartPlanner.Api.Domain.Models;
using SmartPlanner.Api.Services.Planner;

namespace SmartPlanner.Api.Services.Weather;

public class WeatherStation
{
    private readonly List<IWeatherObserver> _observers = new();
    private readonly IWeatherApiClient _client;
    private readonly ILogger<WeatherStation> _logger;
    public WeatherRecord? CurrentWeather { get; private set; }

    public WeatherStation(IWeatherApiClient client, ILogger<WeatherStation> logger)
    {
        _client = client; _logger = logger;
    }

    public void Register(IWeatherObserver obs) => _observers.Add(obs);
    public void Unregister(IWeatherObserver obs) => _observers.Remove(obs);

    public async Task CheckWeatherAsync(string location)
    {
        _logger.LogInformation("Fetching weather for {loc}", location);
        var record = await _client.GetCurrentWeatherAsync(location);
        if (CurrentWeather == null || HasChanged(CurrentWeather, record))
        {
            CurrentWeather = record;
            _logger.LogInformation("Weather changed: {cond}", record.Condition);
            NotifyObservers(record);
        }
    }

    private bool HasChanged(WeatherRecord oldr, WeatherRecord newr)
    {
        return oldr.Condition != newr.Condition || Math.Abs(oldr.Temperature - newr.Temperature) > 0.5;
    }

    private void NotifyObservers(WeatherRecord record)
    {
        foreach (var o in _observers.ToArray())
        {
            try { o.Update(record).Wait(); }
            catch (Exception ex) { _logger.LogError(ex, "Observer error"); }
        }
    }
}
