using System;
using DronePatternsLab.Core.Template;
using DronePatternsLab.Core.Environment;

namespace DronePatternsLab.Core.Missions
{
    public class Rescue : DroneMission
    {
        public Rescue(
            Config.MissionConfig cfg,
            Bridge.DroneController controller,
            Observer.EventBus bus,
            CoR.FailSafeHandler? chain,
            IEnvironment environment)
            : base(cfg, controller, bus, chain, environment) { }

        protected override void PerformPayloadAction()
        {
            Log("Rescue: searching for targets and dropping beacon");
        }
    }
}
