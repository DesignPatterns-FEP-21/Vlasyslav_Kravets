using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Bridge;
using DronePatternsLab.Core.Observer;
using DronePatternsLab.Core.CoR;
using DronePatternsLab.Core.Strategy;
using DronePatternsLab.Core.Environment;

namespace DronePatternsLab.Core.Template
{
    public abstract class DroneMission
    {
        public readonly Config.MissionConfig Config;
        public readonly DroneController Controller;
        public readonly EventBus EventBus;
        public readonly IEnvironment Environment;
        public readonly List<IReactionStrategy> Strategies = new();
        public readonly FailSafeHandler? FailSafeChain;

        public string Status { get; protected set; } = "Created";
        public string? Result { get; protected set; } = null;

        protected List<string> _log = new();

        protected DroneMission(
            Config.MissionConfig cfg,
            DroneController controller,
            EventBus bus,
            FailSafeHandler? chain,
            IEnvironment environment)
        {
            Config = cfg;
            Controller = controller;
            EventBus = bus;
            FailSafeChain = chain;
            Environment = environment;
        }

        public void AddStrategy(IReactionStrategy s) => Strategies.Add(s);
        public void Log(string msg) { _log.Add(msg); Console.WriteLine(msg); }

        // Template method
        public virtual string ExecuteMission()
        {
            try
            {
                Status = "LoadingConfig"; LoadConfig();
                Status = "Subscribing"; SetupEventSubscriptions();
                Status = "Analyzing"; AnalyzeEnvironment();
                Status = "Preflight"; PreflightCheck();

                Status = "Takeoff"; Controller.TakeOff();
                Status = "Navigate"; NavigateToArea();
                Status = "Action"; PerformPayloadAction();

                Status = "Reacting";

                // Subscribe to environment events
                EventBus.Subscribe(ev =>
                {
                    foreach (var s in Strategies)
                        s.React(this, ev.Data);

                    FailSafeChain?.Handle(this, ev.Data);
                });

                // Correct: environment generates events
                Environment.Start();

                Status = "Collect"; CollectAndStoreData();
                Status = "Return"; ReturnToBase();
                Status = "Postprocess"; PostprocessResults();

                Status = "Completed";
                Result = "Success";
            }
            catch (Exception ex)
            {
                Status = "Failed";
                Result = ex.ToString();
            }

            return Result ?? "NoResult";
        }

        protected virtual void LoadConfig() { Log("LoadConfig"); }
        protected virtual void SetupEventSubscriptions() { Log("SetupEventSubscriptions"); }
        protected virtual void AnalyzeEnvironment() { Log("AnalyzeEnvironment"); }
        protected virtual void PreflightCheck() { Log("PreflightCheck"); }
        protected virtual void NavigateToArea() =>
            Controller.GoTo((Config.TargetArea.Lat, Config.TargetArea.Lon));

        protected abstract void PerformPayloadAction();

        protected virtual void CollectAndStoreData() { Log("CollectAndStoreData"); }

        protected virtual void ReturnToBase() =>
            Controller.GoTo((Config.BaseArea.Lat, Config.BaseArea.Lon));

        protected virtual void PostprocessResults() { Log("PostprocessResults"); }
    }
}
