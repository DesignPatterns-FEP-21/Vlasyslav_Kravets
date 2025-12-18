using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Observer;

namespace DronePatternsLab.Core.Environment
{
    public class SurfaceEnvironment : IEnvironment
    {
        public EventBus Bus { get; } = new();
        private readonly Random _rnd = new();
        public IDictionary<string,double> Sample()
        {
            return new Dictionary<string,double>
            {
                ["roughness"] = Math.Round(_rnd.NextDouble()*10.0,2),
                ["obstacle_density"] = Math.Round(_rnd.NextDouble()*1.0,2)
            };
        }
        public void Start()
        {
            for(int i=0;i<3;i++)
            {
                var s = Sample();
                Bus.Publish(new EnvironmentEvent("surface_reading", s));
            }
        }
    }
}
