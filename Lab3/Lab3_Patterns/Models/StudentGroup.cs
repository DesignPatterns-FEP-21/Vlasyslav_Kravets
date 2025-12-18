using System;
using System.Collections.Generic;
using System.Linq;
using Lab3_Patterns.Interfaces;
using Lab3_Patterns.Models.Sessions;
using Lab3_Patterns.Services;

namespace Lab3_Patterns.Models
{
    public class StudentGroup
    {
        public string Name { get; }
        private readonly List<ISession> _sessions = new();

        public StudentGroup(string name)
        {
            Name = name;
        }

        public IReadOnlyList<ISession> Sessions => _sessions.AsReadOnly();

        public void AddSession(ISession session)
        {
            _sessions.Add(session);
        }

        public List<(ISession, ISession)> CheckConflicts()
        {
            return ScheduleValidator.FindConflicts(_sessions);
        }

        public void PrintSchedule()
        {
            Console.WriteLine($"Schedule for group {Name}:");
            foreach (var s in _sessions.OrderBy(s => s.Time))
                Console.WriteLine($" - {s.GetInfo()}");
        }
    }
}
