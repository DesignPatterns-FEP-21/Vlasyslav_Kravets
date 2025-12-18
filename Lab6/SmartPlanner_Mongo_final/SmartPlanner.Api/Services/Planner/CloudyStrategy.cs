using SmartPlanner.Api.Domain.Models;
using System.Collections.Generic;

namespace SmartPlanner.Api.Services.Planner
{
    public class CloudyStrategy : IWeatherStrategy
    {
        public List<Activity> GetActivities(UserPreference pref)
        {
            var list = new List<Activity>();
            list.Add(new Activity { Name = "Visit a museum", Type = "indoor", Priority = 1 });
            list.Add(new Activity { Name = "Coffee with a friend", Type = "social", Priority = 2 });
            return list;
        }
    }
}
