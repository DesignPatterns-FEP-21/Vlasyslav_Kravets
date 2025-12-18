using System;
using Xunit;
using Lab3_Patterns.Models.Courses;
using Lab3_Patterns.Models.Teachers;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Tests
{
    public class CourseFactoryTests
    {
        [Fact]
        public void ProgrammingCourseFactory_CreatesConsistentObjects()
        {
            var factory = new ProgrammingCourseFactory();
            var lecturer = new Lecturer("Dr. Sinkevych");
            var assistant = new Assistant("Dr. Petrenko");
            var mentor = new ExternalMentor("Expert");

            var lecture = factory.CreateLecture(DateTime.Now, "129", lecturer);
            var practical = factory.CreatePractical(DateTime.Now, "3", assistant);
            var cw = factory.CreateCourseWork(mentor);

            Assert.NotNull(lecture);
            Assert.NotNull(practical);
            Assert.NotNull(cw);
            Assert.Contains("GitHubCourseWork", cw.GetInfo());
        }

        [Fact]
        public void DatabasesCourseFactory_CreatesOnlineSubmission()
        {
            var factory = new DatabasesCourseFactory();
            var mentor = new ExternalMentor("Industry");

            var cw = factory.CreateCourseWork(mentor);
            Assert.Contains("OnlineCourseWork", cw.GetInfo());
        }
    }
}
