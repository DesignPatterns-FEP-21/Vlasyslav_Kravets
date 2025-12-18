using SmartPlanner.Api.Domain.Models;
using System.Collections.Generic;

namespace SmartPlanner.Api.Services.Planner
{
    public class RainyStrategy : IWeatherStrategy
    {
        public List<Activity> GetActivities(UserPreference pref)
        {
            var list = new List<Activity>();
            list.Add(new Activity { Name = "Read a book", Type = "indoor", Priority = 1 });
            list.Add(new Activity { Name = "Watch a movie", Type = "indoor", Priority = 2 });
            return list;
        }
    }
}
