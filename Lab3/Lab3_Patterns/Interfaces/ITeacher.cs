namespace Lab3_Patterns.Interfaces
{
    public interface ITeacher
    {
        string Name { get; }
        string Email { get; }
    }
    public interface ICanGiveLecture : ITeacher { }
    public interface ICanLeadPractical : ITeacher { }
    public interface ICanSupervise : ITeacher { }
}
