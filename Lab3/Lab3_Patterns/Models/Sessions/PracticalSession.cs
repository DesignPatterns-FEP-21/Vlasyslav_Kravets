using System;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Sessions
{
    public class PracticalSession : SessionBase
    {
        public PracticalSession(DateTime time, string room, ICanLeadPractical assistant)
            : base(time, room, assistant) { }

        public override string GetInfo()
        {
            return $"Practical: {Time:ddd HH:mm}, Room: {Room}, Assistant: {Teacher.Name}";
        }
    }
}
