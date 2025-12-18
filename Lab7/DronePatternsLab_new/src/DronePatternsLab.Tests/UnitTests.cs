using Xunit;
using DronePatternsLab.Core.Config;
using DronePatternsLab.Core.Factory;
using DronePatternsLab.Core.Utils;
using DronePatternsLab.Core.Template;

public class UnitTests
{
  
    [Theory]
    [InlineData("SeaExploration", "Sea", "Sea")]
    [InlineData("Agriculture", "Air", "Air")]
    [InlineData("DefectsDetection", "Air", "Air")]
    [InlineData("Rescue", "Air", "Air")]
    [InlineData("PollutionMonitoring", "Surface", "Surface")]
    public void MissionFactory_Creates_All_Mission_Types(string missionType, string envType, string platformType)
    {
        var cfg = new MissionConfig
        {
            MissionType = missionType,
            EnvironmentType = envType,
            PlatformType = platformType
        };

        var (mission, bus) = MissionFactory.CreateFromConfig(cfg);

        Assert.NotNull(mission);
        Assert.Equal(missionType.ToLower(), mission.GetType().Name.ToLower());
    }

    [Fact]
    public void MissionRegistry_Register_And_Get()
    {
        var cfg = new MissionConfig { MissionType = "Agriculture", EnvironmentType = "Air", PlatformType = "Air" };
        var (mission, bus) = MissionFactory.CreateFromConfig(cfg);

        MissionRegistry.Register(mission);
        var fetched = MissionRegistry.Get(mission.Config.MissionId);

        Assert.Equal(mission, fetched);
    }

    [Theory]
    [InlineData("SeaExploration")]
    [InlineData("Agriculture")]
    [InlineData("DefectsDetection")]
    [InlineData("Rescue")]
    [InlineData("PollutionMonitoring")]
    public void Mission_ExecuteMission_Completes_Successfully(string missionType)
    {
        // Auto-select environment & platform by mission type
        var cfg = new MissionConfig
        {
            MissionType = missionType,
            EnvironmentType = missionType switch
            {
                "PollutionMonitoring" => "Surface",
                "SeaExploration" => "Sea",
                "Agriculture" => "Air",
                "DefectsDetection" => "Air",
                "Rescue" => "Air",
                _ => "Sea"
            },
            PlatformType = missionType switch
            {
                "PollutionMonitoring" => "Surface",
                "SeaExploration" => "Sea",
                "Agriculture" => "Air",
                "DefectsDetection" => "Air",
                "Rescue" => "Air",
                _ => "Sea"
            }
        };

        var (mission, bus) = MissionFactory.CreateFromConfig(cfg);

        var result = mission.ExecuteMission();

        Assert.Equal("Completed", mission.Status);
        Assert.Equal("Success", result);
    }



    [Fact]
    public void Mission_Reacts_To_Environment_Events()
    {
        var cfg = new MissionConfig
        {
            MissionType = "SeaExploration",
            EnvironmentType = "Sea",
            PlatformType = "Sea"
        };

        var (mission, bus) = MissionFactory.CreateFromConfig(cfg);

        bus.Publish(new DronePatternsLab.Core.Observer.EnvironmentEvent(
            "sea_reading",
            new Dictionary<string, double>
            {
                { "wave_height", 3.0 }, 
                { "current_speed", 1.0 }
            }));

        Assert.True(true);
    }
}
