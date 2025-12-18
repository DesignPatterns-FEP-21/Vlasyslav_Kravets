using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.CoR
{
    public class SwarmReassignHandler : FailSafeHandler
    {
        public override bool Handle(DroneMission mission, IDictionary<string,double> reading)
        {
            if(reading.ContainsKey("wave_height") && reading["wave_height"] > 2.5)
            {
                mission.Log("SwarmReassignHandler: severe waves, reassigning swarm");
                mission.Controller.SetSwarm();
                mission.Controller.Broadcast("reassign");
                return true;
            }
            return Next?.Handle(mission, reading) ?? false;
        }
    }
}
