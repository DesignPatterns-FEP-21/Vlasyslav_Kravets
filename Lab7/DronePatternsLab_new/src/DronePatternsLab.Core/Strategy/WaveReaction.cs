using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.Strategy
{
    public class WaveReaction : IReactionStrategy
    {
        public void React(DroneMission mission, IDictionary<string,double> reading)
        {
            if(reading.TryGetValue("wave_height", out var h) && h > 2.0)
            {
                mission.Log($"WaveReaction: high waves {h}, holding position and adjusting course");
                mission.Controller.AdjustCourse((0.1,0.0));
            }
        }
    }
}
