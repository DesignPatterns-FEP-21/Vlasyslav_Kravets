using System;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Sessions
{
    public abstract class SessionBase : ISession
    {
        public DateTime Time { get; protected set; }
        public string Room { get; protected set; }
        public ITeacher Teacher { get; protected set; }

        protected SessionBase(DateTime time, string room, ITeacher teacher)
        {
            Time = time;
            Room = room;
            Teacher = teacher;
        }

        public abstract string GetInfo();
    }
}
