using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.Strategy
{
    public class WindReaction : IReactionStrategy
    {
        public void React(DroneMission mission, IDictionary<string,double> reading)
        {
            if(reading.TryGetValue("wind_speed", out var w) && w > 12.0)
            {
                mission.Log($"WindReaction: strong wind {w}, switching to swarm mode and holding");
                mission.Controller.SetSwarm();
                mission.Controller.AdjustCourse((0.0, -0.1));
                mission.Controller.TakeOff(); // sample action
            }
        }
    }
}
