using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Teachers
{
    public abstract class TeacherBase : ITeacher
    {
        public string Name { get; protected set; }
        public string Email { get; protected set; }

        protected TeacherBase(string name, string email = "")
        {
            Name = name;
            Email = email;
        }
    }
}
