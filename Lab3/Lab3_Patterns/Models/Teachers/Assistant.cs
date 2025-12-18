using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Teachers
{
    public class Assistant : TeacherBase, ICanLeadPractical, ICanSupervise
    {
        public Assistant(string name, string email = "") : base(name, email) { }
    }
}
