using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Courseworks
{
    public class OralDefense : CourseWorkBase
    {
        public bool IsDefended { get; private set; } = false;

        public OralDefense(string title) : base(title) { }

        public void MarkDefended()
        {
            IsDefended = true;
        }

        public override string GetInfo()
        {
            return $"OralDefense: {Title}, Defended: {IsDefended}, Supervisor: {Supervisor?.Name}";
        }
    }
}
