using System.Collections.Concurrent;
using DronePatternsLab.Core.Template;

namespace DronePatternsLab.Core.Utils
{
    public static class MissionRegistry
    {
        private static ConcurrentDictionary<string, DroneMission> _store = new();
        public static void Register(DroneMission m) => _store[m.Config.MissionId] = m;
        public static DroneMission? Get(string id) => _store.TryGetValue(id, out var m) ? m : null;
    }
}
