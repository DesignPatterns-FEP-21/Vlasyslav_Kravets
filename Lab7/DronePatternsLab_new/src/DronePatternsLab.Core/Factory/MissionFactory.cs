using System;
using DronePatternsLab.Core.Config;
using DronePatternsLab.Core.Bridge;
using DronePatternsLab.Core.Environment;
using DronePatternsLab.Core.Observer;
using DronePatternsLab.Core.Missions;
using DronePatternsLab.Core.Strategy;
using DronePatternsLab.Core.CoR;

namespace DronePatternsLab.Core.Factory
{
    public static class MissionFactory
    {
        public static (Template.DroneMission mission, EventBus bus) CreateFromConfig(MissionConfig cfg)
        {
            // Environment selection
            IEnvironment env = cfg.EnvironmentType.ToLower() switch
            {
                "air" => new AirEnvironment(),
                "surface" => new SurfaceEnvironment(),
                _ => new SeaEnvironment(),
            };

            // Platform selection (Bridge implementor)
            IMovementImplementor impl = cfg.PlatformType.ToLower() switch
            {
                "air" => new AirPlatform(),
                "surface" => new SurfacePlatform(),
                _ => new SeaPlatform(),
            };

            var controller = new DroneController(impl);

            // Fail-safe chain build (CoR)
            var reroute = new ReRouteHandler();
            var adjust = new AdjustAltitudeHandler();
            var swarm = new SwarmReassignHandler();
            var emergency = new EmergencyLandHandler();

            reroute.SetNext(adjust);
            adjust.SetNext(swarm);
            swarm.SetNext(emergency);

            // Mission creation — FIXED (added `env` as last argument)
            Template.DroneMission mission = cfg.MissionType.ToLower() switch
            {
                "agriculture" =>
                    new Agriculture(cfg, controller, env.Bus, reroute, env),

                "defectsdetection" =>
                    new DefectsDetection(cfg, controller, env.Bus, reroute, env),

                "rescue" =>
                    new Rescue(cfg, controller, env.Bus, reroute, env),

                "pollutionmonitoring" =>
                    new PollutionMonitoring(cfg, controller, env.Bus, reroute, env),

                _ => // SeaExploration (default)
                    new SeaExploration(cfg, controller, env.Bus, reroute, env),
            };

            // Add default strategies (Strategy pattern)
            mission.AddStrategy(new WaveReaction());
            mission.AddStrategy(new WindReaction());

            return (mission, env.Bus);
        }
    }
}
