using SmartPlanner.Api.Domain.Models;
using System.Collections.Generic;

namespace SmartPlanner.Api.Services.Planner
{
    public class SnowyStrategy : IWeatherStrategy
    {
        public List<Activity> GetActivities(UserPreference pref)
        {
            var list = new List<Activity>();
            list.Add(new Activity { Name = "Skiing (if possible)", Type = "outdoor", Priority = 1 });
            list.Add(new Activity { Name = "Hot chocolate", Type = "indoor", Priority = 2 });
            return list;
        }
    }
}
