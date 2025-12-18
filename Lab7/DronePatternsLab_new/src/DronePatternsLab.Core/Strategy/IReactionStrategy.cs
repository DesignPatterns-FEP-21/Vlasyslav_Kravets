using System.Collections.Generic;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.Strategy
{
    public interface IReactionStrategy
    {
        void React(DroneMission mission, IDictionary<string,double> reading);
    }
}
