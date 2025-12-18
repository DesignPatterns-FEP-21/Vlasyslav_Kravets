using System;

namespace DronePatternsLab.Core.Config
{
    public record Coord(double Lat, double Lon);

    public class MissionConfig
    {
        public string MissionId { get; init; } = Guid.NewGuid().ToString();
        public string MissionType { get; init; } = "SeaExploration";
        public string EnvironmentType { get; init; } = "Sea";
        public string PlatformType { get; init; } = "Sea";
        public string Mode { get; init; } = "single";
        public Coord TargetArea { get; init; } = new Coord(0,0);
        public Coord BaseArea { get; init; } = new Coord(0,0);
        public System.Collections.Generic.Dictionary<string,double> Thresholds { get; init; } = new();
        public System.Collections.Generic.Dictionary<string,string> BehaviorParams { get; init; } = new();
    }
}
