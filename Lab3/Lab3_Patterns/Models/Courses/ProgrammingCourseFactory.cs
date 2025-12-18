using System;
using Lab3_Patterns.Interfaces;
using Lab3_Patterns.Models.Sessions;
using Lab3_Patterns.Models.Courseworks;

namespace Lab3_Patterns.Models.Courses
{
    public class ProgrammingCourseFactory : ICourseFactory
    {
        public ISession CreateLecture(DateTime time, string room, ICanGiveLecture lecturer)
        {
            return new LectureSession(time, room, lecturer);
        }

        public ISession CreatePractical(DateTime time, string room, ICanLeadPractical assistant)
        {
            return new PracticalSession(time, room, assistant);
        }

        public ICourseWork CreateCourseWork(ICanSupervise supervisor = null)
        {
            var cw = new GitHubSubmission("Final Programming Project");
            if (supervisor != null) cw.AssignSupervisor(supervisor);
            return cw;
        }
    }
}
