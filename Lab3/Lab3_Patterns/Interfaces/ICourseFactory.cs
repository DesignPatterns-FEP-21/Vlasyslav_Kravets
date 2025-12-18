using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Interfaces
{
    public interface ICourseFactory
    {
        ISession CreateLecture(System.DateTime time, string room, ICanGiveLecture lecturer);
        ISession CreatePractical(System.DateTime time, string room, ICanLeadPractical assistant);
        ICourseWork CreateCourseWork(ICanSupervise supervisor = null);
    }
}
