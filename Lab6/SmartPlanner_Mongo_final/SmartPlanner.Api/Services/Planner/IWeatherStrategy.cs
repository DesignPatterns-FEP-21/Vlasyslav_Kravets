using SmartPlanner.Api.Domain.Models;
using System.Collections.Generic;

namespace SmartPlanner.Api.Services.Planner
{
    public interface IWeatherStrategy
    {
        List<Activity> GetActivities(UserPreference pref);
    }
}
