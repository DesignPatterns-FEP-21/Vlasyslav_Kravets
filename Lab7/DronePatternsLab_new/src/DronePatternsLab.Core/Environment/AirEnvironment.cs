using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Observer;

namespace DronePatternsLab.Core.Environment
{
    public class AirEnvironment : IEnvironment
    {
        public EventBus Bus { get; } = new();
        private readonly Random _rnd = new();
        public IDictionary<string,double> Sample()
        {
            return new Dictionary<string,double>
            {
                ["wind_speed"] = Math.Round(_rnd.NextDouble()*20.0,2),
                ["visibility"] = Math.Round(1 + _rnd.NextDouble()*9.0,2)
            };
        }
        public void Start()
        {
            for(int i=0;i<3;i++)
            {
                var s = Sample();
                Bus.Publish(new EnvironmentEvent("air_reading", s));
            }
        }
    }
}
