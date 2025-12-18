using System;
using System.Collections.Generic;
using System.Threading;
using DronePatternsLab.Core.Observer;

namespace DronePatternsLab.Core.Environment
{
    public class SeaEnvironment : IEnvironment
    {
        public EventBus Bus { get; } = new();
        private readonly Random _rnd = new();
        public IDictionary<string,double> Sample()
        {
            return new Dictionary<string,double>
            {
                ["wave_height"] = Math.Round(0.5 + _rnd.NextDouble()*3.0,2),
                ["current_speed"] = Math.Round(_rnd.NextDouble()*2.0,2),
            };
        }
        public void Start()
        {
            // For simulation we can publish a few events synchronously
            for(int i=0;i<3;i++)
            {
                var s = Sample();
                Bus.Publish(new EnvironmentEvent("sea_reading", s));
            }
        }
    }
}
