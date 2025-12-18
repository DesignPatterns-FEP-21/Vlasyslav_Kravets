using System;
using System.Collections.Generic;
using DronePatternsLab.Core.Observer;

namespace DronePatternsLab.Core.Environment
{
    public interface IEnvironment
    {
        EventBus Bus { get; }
        IDictionary<string,double> Sample();
        void Start();
        void Subscribe(Action<EnvironmentEvent> cb) => Bus.Subscribe(cb);
    }
}
