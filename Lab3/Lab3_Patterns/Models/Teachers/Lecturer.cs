using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Teachers
{
    public class Lecturer : TeacherBase, ICanGiveLecture, ICanSupervise
    {
        public Lecturer(string name, string email = "") : base(name, email) { }
    }
}
