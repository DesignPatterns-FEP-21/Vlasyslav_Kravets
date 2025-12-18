using SmartPlanner.Api.Services.Weather;
using SmartPlanner.Api.Domain.Models;
using Xunit;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace SmartPlanner.Tests;

class FakeObserver : SmartPlanner.Api.Services.Planner.IWeatherObserver
{
    public List<WeatherRecord> Received { get; } = new();
    public Task Update(WeatherRecord newWeather)
    {
        Received.Add(newWeather);
        return Task.CompletedTask;
    }
}

public class WeatherStationTests
{
    [Fact]
    public async Task WeatherStation_Notifies_Observers_On_Change()
    {
        var client = new FakeClient();
        var logger = new Microsoft.Extensions.Logging.Abstractions.NullLogger<WeatherStation>();
        var station = new WeatherStation(client, logger);
        var obs = new FakeObserver();
        station.Register(obs);

        await station.CheckWeatherAsync("Kyiv"); 
        await station.CheckWeatherAsync("Kyiv"); 
        client.NextCondition = "Rain";
        await station.CheckWeatherAsync("Kyiv"); 

        Assert.True(obs.Received.Count >= 2);
    }
}

class FakeClient : IWeatherApiClient
{
    private int _calls = 0;
    public string NextCondition { get; set; } = "Clear";
    public Task<WeatherRecord> GetCurrentWeatherAsync(string location)
    {
        _calls++;
        var cond = _calls == 1 ? "Clear" : NextCondition;
        var rec = new WeatherRecord { Date = DateTime.UtcNow.Date, Location = location, Condition = cond, Temperature = 20, RawJson = "{}" };
        return Task.FromResult(rec);
    }
}
