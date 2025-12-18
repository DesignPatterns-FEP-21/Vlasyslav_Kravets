using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Interfaces
{
    public interface ICourseWork
    {
        string Title { get; }
        ICanSupervise Supervisor { get; set; }
        void AssignSupervisor(ICanSupervise mentor);
        string GetInfo();
    }
}
