using System;
using Xunit;
using Lab3_Patterns.Models.Sessions;
using Lab3_Patterns.Models.Teachers;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Tests
{
    public class SessionFactoryTests
    {
        [Fact]
        public void LectureFactory_CreatesLectureSession()
        {
            var factory = new LectureFactory();
            var lecturer = new Lecturer("Dr. Sinkevych");
            var session = factory.CreateSession(DateTime.Now, "129", lecturer);

            Assert.IsType<LectureSession>(session);
            Assert.Equal("129", session.Room);
            Assert.Equal(lecturer.Name, session.Teacher.Name);
        }

        [Fact]
        public void PracticalFactory_CreatesPracticalSession()
        {
            var factory = new PracticalFactory();
            var assistant = new Assistant("Dr. Petrenko");
            var session = factory.CreateSession(DateTime.Now, "3", assistant);

            Assert.IsType<PracticalSession>(session);
            Assert.Equal("3", session.Room);
        }

        [Fact]
        public void LectureFactory_Throws_When_TeacherCannotLecture()
        {
            var factory = new LectureFactory();
            var mentor = new ExternalMentor("Industry Expert");

            Assert.Throws<InvalidOperationException>(() =>
                factory.CreateSession(DateTime.Now, "101", mentor));
        }
    }
}
