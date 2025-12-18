using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Courseworks
{
    public abstract class CourseWorkBase : ICourseWork
    {
        public string Title { get; protected set; }
        public ICanSupervise Supervisor { get; set; }

        protected CourseWorkBase(string title)
        {
            Title = title;
        }

        public virtual void AssignSupervisor(ICanSupervise mentor)
        {
            Supervisor = mentor;
        }

        public abstract string GetInfo();
    }
}
