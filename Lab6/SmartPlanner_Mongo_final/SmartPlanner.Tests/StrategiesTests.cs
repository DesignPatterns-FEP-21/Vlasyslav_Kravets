using SmartPlanner.Api.Domain.Models;
using SmartPlanner.Api.Services.Planner;
using Xunit;
using System.Linq;

namespace SmartPlanner.Tests;

public class StrategiesTests
{
    [Fact]
    public void SunnyStrategy_Returns_Outdoor_Activities()
    {
        var strategy = new SunnyStrategy();
        var pref = new UserPreference { UserId = "user1" };
        var acts = strategy.GetActivities(pref);
        Assert.NotEmpty(acts);
        Assert.Contains(acts, a => a.Type == "outdoor");
    }

    [Fact]
    public void RainyStrategy_Returns_Indoor_Activities()
    {
        var strategy = new RainyStrategy();
        var pref = new UserPreference { UserId = "user2" };
        var acts = strategy.GetActivities(pref);
        Assert.NotEmpty(acts);
        Assert.Contains(acts, a => a.Type == "indoor");
    }

    [Fact]
    public void CloudyStrategy_Returns_Social_Or_Indoor()
    {
        var strategy = new CloudyStrategy();
        var pref = new UserPreference { UserId = "user3" };
        var acts = strategy.GetActivities(pref);
        Assert.NotEmpty(acts);
        Assert.True(acts.Any(a => a.Type == "indoor" || a.Type == "social"));
    }
}
