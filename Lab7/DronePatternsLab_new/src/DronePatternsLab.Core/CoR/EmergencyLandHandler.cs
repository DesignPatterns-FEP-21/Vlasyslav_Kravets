using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.CoR
{
    public class EmergencyLandHandler : FailSafeHandler
    {
        public override bool Handle(DroneMission mission, IDictionary<string,double> reading)
        {
            if(reading.ContainsKey("current_speed") && reading["current_speed"] > 1.8)
            {
                mission.Log("EmergencyLandHandler: dangerous current, performing emergency land/dock");
                mission.Controller.Land();
                return true;
            }
            return Next?.Handle(mission, reading) ?? false;
        }
    }
}
