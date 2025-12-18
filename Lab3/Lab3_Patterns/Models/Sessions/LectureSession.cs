using System;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Sessions
{
    public class LectureSession : SessionBase
    {
        public LectureSession(DateTime time, string room, ICanGiveLecture lecturer)
            : base(time, room, lecturer) { }

        public override string GetInfo()
        {
            return $"Lecture: {Time:ddd HH:mm}, Room: {Room}, Lecturer: {Teacher.Name}";
        }
    }
}
