using Microsoft.Extensions.Logging;
using SmartPlanner.Api.Domain.Models;

namespace SmartPlanner.Api.Services.Planner;

public class DayPlanner : IDayPlanner
{
    private readonly IPlanRepository _repo;
    private readonly ILogger<DayPlanner> _logger;

    public DayPlanner(IPlanRepository repo, ILogger<DayPlanner> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task Update(WeatherRecord newWeather)
    {
        _logger.LogInformation("DayPlanner: updating plans for weather {cond}", newWeather.Condition);

        // ??    MongoDB
        var prefs = await _repo.GetAllPreferencesAsync();

        foreach (var pref in prefs)
        {
            var activities = ResolveStrategy(newWeather.Condition, pref);

            var plan = new Plan
            {
                Date = DateTime.UtcNow.Date,
                Location = newWeather.Location,
                WeatherRecord = newWeather,
                UserId = pref.UserId,
                Activities = activities
            };

            await _repo.SavePlanAsync(plan);
        }
    }

    private List<Activity> ResolveStrategy(string condition, UserPreference pref)
    {
        var cond = condition.ToLowerInvariant();
        var list = new List<Activity>();

        if (cond.Contains("rain"))
        {
            list.Add(new Activity { Name = "Read a book", Type = "indoor", Priority = 1 });
            list.Add(new Activity { Name = "Watch a movie", Type = "indoor", Priority = 2 });
        }
        else if (cond.Contains("snow"))
        {
            list.Add(new Activity { Name = "Skiing (if possible)", Type = "outdoor", Priority = 1 });
            list.Add(new Activity { Name = "Hot chocolate", Type = "indoor", Priority = 2 });
        }
        else // sunny or other
        {
            list.Add(new Activity { Name = "Walk in the park", Type = "outdoor", Priority = 1 });
            list.Add(new Activity { Name = "Picnic", Type = "outdoor", Priority = 2 });
        }

        return list;
    }
}
