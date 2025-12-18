using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.CoR
{
    public class AdjustAltitudeHandler : FailSafeHandler
    {
        public override bool Handle(DroneMission mission, IDictionary<string,double> reading)
        {
            if(reading.ContainsKey("wind_speed") && reading["wind_speed"] > 15.0)
            {
                mission.Log("AdjustAltitudeHandler: strong wind, increasing altitude (simulated)");
                mission.Controller.AdjustCourse((0.0,0.2));
                return true;
            }
            return Next?.Handle(mission, reading) ?? false;
        }
    }
}
