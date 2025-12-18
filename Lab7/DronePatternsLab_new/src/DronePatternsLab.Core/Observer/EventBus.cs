using System;
using System.Collections.Generic;

namespace DronePatternsLab.Core.Observer
{
    public record EnvironmentEvent(string Type, IDictionary<string,double> Data);

    public class EventBus
    {
        private readonly List<Action<EnvironmentEvent>> _subs = new();
        public void Subscribe(Action<EnvironmentEvent> cb) => _subs.Add(cb);
        public void Publish(EnvironmentEvent ev)
        {
            foreach(var s in _subs) s(ev);
        }
    }
}
