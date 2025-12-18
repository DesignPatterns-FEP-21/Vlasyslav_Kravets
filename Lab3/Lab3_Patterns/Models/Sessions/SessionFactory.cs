using System;
using Lab3_Patterns.Interfaces;
using Lab3_Patterns.Models.Sessions;

namespace Lab3_Patterns.Models.Sessions
{
    public abstract class SessionFactory
    {
        public abstract ISession CreateSession(DateTime time, string room, ITeacher teacher);
    }

    public class LectureFactory : SessionFactory
    {
        public override ISession CreateSession(DateTime time, string room, ITeacher teacher)
        {
            if (teacher is ICanGiveLecture lec)
                return new LectureSession(time, room, lec);
            throw new System.InvalidOperationException("Teacher cannot give a lecture.");
        }
    }

    public class PracticalFactory : SessionFactory
    {
        public override ISession CreateSession(DateTime time, string room, ITeacher teacher)
        {
            if (teacher is ICanLeadPractical ast)
                return new PracticalSession(time, room, ast);
            throw new System.InvalidOperationException("Teacher cannot lead a practical.");
        }
    }
}
