using System;
using Xunit;
using Lab3_Patterns.Models;
using Lab3_Patterns.Models.Courses;
using Lab3_Patterns.Models.Teachers;

namespace Lab3_Patterns.Tests
{
    public class IntegrationTests
    {
        [Fact]
        public void GroupEnrollment_DetectsScheduleConflict()
        {
            var group = new StudentGroup("FeP-21");
            var courseFactory = new ProgrammingCourseFactory();
            var lecturer = new Lecturer("Dr. Lektor");
            var assistant = new Assistant("Dr. Assistant");

            var s1 = courseFactory.CreateLecture(new DateTime(2025, 10, 5, 13, 30, 0), "101", lecturer);
            var s2 = courseFactory.CreatePractical(new DateTime(2025, 10, 5, 13, 30, 0), "102", assistant); // same time

            group.AddSession(s1);
            group.AddSession(s2);

            var conflicts = group.CheckConflicts();
            Assert.Single(conflicts);
        }

        [Fact]
        public void CourseWork_AssignsSupervisorProperly()
        {
            var mentor = new ExternalMentor("Industry Expert");
            var factory = new DatabasesCourseFactory();

            var cw = factory.CreateCourseWork(mentor);
            Assert.Contains(mentor.Name, cw.GetInfo());
        }

        [Fact]
        public void GroupSchedule_PrintDoesNotThrow()
        {
            var group = new StudentGroup("FeP-22");
            var factory = new MathCourseFactory();
            var lecturer = new Lecturer("Math Pro");
            var assistant = new Assistant("Helper");

            var lecture = factory.CreateLecture(DateTime.Now, "A1", lecturer);
            var practical = factory.CreatePractical(DateTime.Now.AddHours(2), "A2", assistant);

            group.AddSession(lecture);
            group.AddSession(practical);

            // Just ensure that no exceptions occur
            group.PrintSchedule();
        }
    }
}
