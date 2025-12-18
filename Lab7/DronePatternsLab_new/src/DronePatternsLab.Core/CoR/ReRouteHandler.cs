using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.CoR
{
    public class ReRouteHandler : FailSafeHandler
    {
        public override bool Handle(DroneMission mission, IDictionary<string,double> reading)
        {
            if(reading.ContainsKey("obstacle_density") && reading["obstacle_density"] > 0.7)
            {
                mission.Log("ReRouteHandler: obstacle dense, rerouting");
                mission.Controller.AdjustCourse((0.5,0.5));
                return true;
            }
            return Next?.Handle(mission, reading) ?? false;
        }
    }
}
