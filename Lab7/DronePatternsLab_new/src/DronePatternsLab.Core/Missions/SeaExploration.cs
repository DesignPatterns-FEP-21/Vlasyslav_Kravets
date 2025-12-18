using System;
using DronePatternsLab.Core.Template;
using DronePatternsLab.Core.Environment;

namespace DronePatternsLab.Core.Missions
{
    public class SeaExploration : DroneMission
    {
        public SeaExploration(
            Config.MissionConfig cfg,
            Bridge.DroneController controller,
            Observer.EventBus bus,
            CoR.FailSafeHandler? chain,
            IEnvironment environment)
            : base(cfg, controller, bus, chain, environment)
        {
        }

        protected override void PerformPayloadAction()
        {
            Log("SeaExploration: scanning water column");
        }
    }
}
