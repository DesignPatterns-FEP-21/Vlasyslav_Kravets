using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using SmartPlanner.Api.Services.Weather;

namespace SmartPlanner.Api.Services.Scheduling;

public class WeatherPollingService : BackgroundService
{
    private readonly WeatherStation _station;
    private readonly ILogger<WeatherPollingService> _logger;
    private readonly IConfiguration _cfg;
    private readonly TimeSpan _interval;

    public WeatherPollingService(WeatherStation station, IConfiguration cfg, ILogger<WeatherPollingService> logger)
    {
        _station = station; _cfg = cfg; _logger = logger;
        var minutes = cfg.GetValue<int?>("Weather:PollingMinutes") ?? 30;
        _interval = TimeSpan.FromMinutes(minutes);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var location = _cfg["Weather:Location"] ?? "Kyiv";
        _logger.LogInformation("WeatherPollingService starting for {loc} every {min} minutes", location, _interval.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await _station.CheckWeatherAsync(location);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Polling error");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }
}
