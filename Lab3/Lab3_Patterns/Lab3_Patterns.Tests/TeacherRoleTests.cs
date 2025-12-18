using Xunit;
using Lab3_Patterns.Models.Teachers;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Tests
{
    public class TeacherRoleTests
    {
        [Fact]
        public void Lecturer_ImplementsLectureAndSupervise()
        {
            var t = new Lecturer("Dr. Lektor");
            Assert.IsAssignableFrom<ICanGiveLecture>(t);
            Assert.IsAssignableFrom<ICanSupervise>(t);
        }

        [Fact]
        public void Assistant_ImplementsPracticalAndSupervise()
        {
            var a = new Assistant("Dr. Petrenko");
            Assert.IsAssignableFrom<ICanLeadPractical>(a);
            Assert.IsAssignableFrom<ICanSupervise>(a);
        }

        [Fact]
        public void ExternalMentor_CannotLectureOrLeadPractical()
        {
            var m = new ExternalMentor("Expert");
            Assert.False(m is ICanGiveLecture);
            Assert.False(m is ICanLeadPractical);
        }
    }
}
