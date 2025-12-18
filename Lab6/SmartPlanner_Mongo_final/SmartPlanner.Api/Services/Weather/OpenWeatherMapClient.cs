using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using SmartPlanner.Api.Domain.Models;

namespace SmartPlanner.Api.Services.Weather;

public class OpenWeatherMapClient : IWeatherApiClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _cfg;
    private readonly ILogger<OpenWeatherMapClient> _logger;

    public OpenWeatherMapClient(HttpClient http, IConfiguration cfg, ILogger<OpenWeatherMapClient> logger)
    {
        _http = http; _cfg = cfg; _logger = logger;
    }

    public async Task<WeatherRecord> GetCurrentWeatherAsync(string location)
    {
        var apiKey = _cfg["OpenWeather:ApiKey"];
        if (string.IsNullOrEmpty(apiKey)) throw new InvalidOperationException("OpenWeather API key is not configured.");
        var url = $"https://api.openweathermap.org/data/2.5/weather?q={location}&units=metric&appid={apiKey}";
        var res = await _http.GetAsync(url);
        res.EnsureSuccessStatusCode();
        var json = await res.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var cond = root.GetProperty("weather")[0].GetProperty("main").GetString() ?? "Unknown";
        var temp = root.GetProperty("main").GetProperty("temp").GetDouble();
        return new WeatherRecord
        {
            Date = DateTime.UtcNow.Date,
            Location = location,
            Condition = cond,
            Temperature = temp,
            RawJson = json
        };
    }
}
