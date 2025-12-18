using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Teachers
{
    public class ExternalMentor : TeacherBase, ICanSupervise
    {
        public ExternalMentor(string name, string email = "") : base(name, email) { }
    }
}
