using System;
using DronePatternsLab.Core.Template;
using DronePatternsLab.Core.Environment;

namespace DronePatternsLab.Core.Missions
{
    public class DefectsDetection : DroneMission
    {
        public DefectsDetection(
            Config.MissionConfig cfg,
            Bridge.DroneController controller,
            Observer.EventBus bus,
            CoR.FailSafeHandler? chain,
            IEnvironment environment)
            : base(cfg, controller, bus, chain, environment) { }

        protected override void PerformPayloadAction()
        {
            Log("DefectsDetection: performing high-resolution imagery");
        }
    }
}
