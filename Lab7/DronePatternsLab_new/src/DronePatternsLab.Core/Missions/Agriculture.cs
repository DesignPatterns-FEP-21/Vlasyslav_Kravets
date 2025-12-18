using System;
using DronePatternsLab.Core.Template;
using DronePatternsLab.Core.Environment;

namespace DronePatternsLab.Core.Missions
{
    public class Agriculture : DroneMission
    {
        public Agriculture(
            Config.MissionConfig cfg,
            Bridge.DroneController controller,
            Observer.EventBus bus,
            CoR.FailSafeHandler? chain,
            IEnvironment environment)
            : base(cfg, controller, bus, chain, environment) { }

        protected override void PerformPayloadAction()
        {
            Log("Agriculture: spraying / imaging crops");
        }
    }
}
