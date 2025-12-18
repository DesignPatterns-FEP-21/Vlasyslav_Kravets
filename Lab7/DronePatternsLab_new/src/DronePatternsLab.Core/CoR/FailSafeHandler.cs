using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.CoR
{
    public abstract class FailSafeHandler
    {
        protected FailSafeHandler? Next;
        public void SetNext(FailSafeHandler next) => Next = next;
        public abstract bool Handle(DroneMission mission, IDictionary<string,double> reading);
    }
}
