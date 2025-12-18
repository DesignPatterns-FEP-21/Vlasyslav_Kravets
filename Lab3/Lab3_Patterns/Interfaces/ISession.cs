using System;

namespace Lab3_Patterns.Interfaces
{
    public interface ISession
    {
        DateTime Time { get; }
        string Room { get; }
        ITeacher Teacher { get; }
        string GetInfo();
    }
}
