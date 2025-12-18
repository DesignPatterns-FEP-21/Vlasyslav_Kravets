using SmartPlanner.Api.Domain.Models;
using System.Collections.Generic;

namespace SmartPlanner.Api.Services.Planner
{
    public class SunnyStrategy : IWeatherStrategy
    {
        public List<Activity> GetActivities(UserPreference pref)
        {
            var list = new List<Activity>();
            list.Add(new Activity { Name = "Walk in the park", Type = "outdoor", Priority = 1 });
            list.Add(new Activity { Name = "Picnic", Type = "outdoor", Priority = 2 });
            return list;
        }
    }
}
