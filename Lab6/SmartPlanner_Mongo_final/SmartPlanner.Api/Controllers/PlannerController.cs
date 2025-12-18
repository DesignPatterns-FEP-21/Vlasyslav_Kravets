using Microsoft.AspNetCore.Mvc;
using SmartPlanner.Api.Services.Planner;
using SmartPlanner.Api.Services.Weather;
using SmartPlanner.Api.Domain.Models;

namespace SmartPlanner.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlannerController : ControllerBase
{
    private readonly IPlanRepository _repo;
    private readonly WeatherStation _station;

    public PlannerController(IPlanRepository repo, WeatherStation station)
    {
        _repo = repo;
        _station = station;
    }

    [HttpGet("current/{userId}")]
    public async Task<IActionResult> GetCurrent(string userId)
    {
        var plan = await _repo.GetLatestPlanAsync(userId);
        if (plan == null) return NotFound();
        return Ok(plan);
    }

    [HttpGet("history/{userId}")]
    public async Task<IActionResult> History(string userId)
    {
        var plans = await _repo.GetPlansAsync(userId);
        return Ok(plans);
    }

    [HttpPost("refresh/{userId}")]
    public async Task<IActionResult> Refresh(string userId)
    {
        var loc = "Kyiv";
        await _station.CheckWeatherAsync(loc);
        var weather = _station.CurrentWeather;
        if (weather == null) return StatusCode(500, "Weather unavailable");

        // build activities based on condition (simple resolver same as DayPlanner)
        var activities = ResolveStrategy(weather.Condition);

        var plan = new Plan
        {
            Date = DateTime.UtcNow.Date,
            Location = weather.Location,
            WeatherRecord = weather,
            UserId = userId,
            Activities = activities
        };

        await _repo.SavePlanAsync(plan);

        return Ok(plan);
    }

    private List<Activity> ResolveStrategy(string condition)
{
    var cond = condition?.ToLowerInvariant() ?? "";
    var list = new List<Activity>();

    // 🌧️ RAIN
    if (cond.Contains("rain"))
    {
        list.Add(new Activity { Name = "Read a book", Type = "indoor", Priority = 1 });
        list.Add(new Activity { Name = "Watch a movie", Type = "indoor", Priority = 2 });
        list.Add(new Activity { Name = "Cooking something warm", Type = "indoor", Priority = 3 });
        list.Add(new Activity { Name = "Home workout", Type = "fitness", Priority = 4 });
        list.Add(new Activity { Name = "Work on a personal project", Type = "productive", Priority = 5 });
        list.Add(new Activity { Name = "Board games", Type = "indoor", Priority = 6 });
    }
    // ❄️ SNOW
    else if (cond.Contains("snow"))
    {
        list.Add(new Activity { Name = "Walk in the snowy city", Type = "outdoor", Priority = 1 });
        list.Add(new Activity { Name = "Hot chocolate in a cafe", Type = "social", Priority = 2 });
        list.Add(new Activity { Name = "Ice skating", Type = "outdoor", Priority = 3 });
        list.Add(new Activity { Name = "Winter photos", Type = "creative", Priority = 4 });
        list.Add(new Activity { Name = "Warm indoor reading", Type = "indoor", Priority = 5 });
        list.Add(new Activity { Name = "Watch a cozy series", Type = "relaxation", Priority = 6 });
    }
    // ☁️ CLOUDY
    else if (cond.Contains("cloud"))
    {
        list.Add(new Activity { Name = "Visit a museum", Type = "indoor", Priority = 1 });
        list.Add(new Activity { Name = "Coffee with a friend", Type = "social", Priority = 2 });
        list.Add(new Activity { Name = "Study or work in a coworking", Type = "productive", Priority = 3 });
        list.Add(new Activity { Name = "Go to a shopping mall", Type = "indoor", Priority = 4 });
        list.Add(new Activity { Name = "Plan your week", Type = "productive", Priority = 5 });
        list.Add(new Activity { Name = "Creative sketching", Type = "creative", Priority = 6 });
    }
    // ☀️ CLEAR / SUNNY / DEFAULT
    else
    {
        list.Add(new Activity { Name = "Walk in the park", Type = "outdoor", Priority = 1 });
        list.Add(new Activity { Name = "Bike ride", Type = "outdoor", Priority = 2 });
        list.Add(new Activity { Name = "Jogging session", Type = "fitness", Priority = 3 });
        list.Add(new Activity { Name = "Take nature photos", Type = "creative", Priority = 4 });
        list.Add(new Activity { Name = "Outdoor games", Type = "fun", Priority = 5 });
        list.Add(new Activity { Name = "Read a book outside", Type = "relaxation", Priority = 6 });
    }

    return list;
}

}
