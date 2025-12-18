using System;
using System.Collections.Generic;
using System.Linq;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Services
{
    public static class ScheduleValidator
    {
        public static List<(ISession, ISession)> FindConflicts(IEnumerable<ISession> sessions)
        {
            var list = sessions.OrderBy(s => s.Time).ToList();
            var conflicts = new List<(ISession, ISession)>();

            for (int i = 0; i < list.Count; i++)
            {
                for (int j = i + 1; j < list.Count; j++)
                {
                    if (list[i].Time == list[j].Time)
                        conflicts.Add((list[i], list[j]));
                }
            }

            return conflicts;
        }
    }
}
