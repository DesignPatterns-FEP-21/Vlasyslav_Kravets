using System;
using Lab3_Patterns.Models;
using Lab3_Patterns.Models.Courses;
using Lab3_Patterns.Models.Teachers;
using Lab3_Patterns.Interfaces;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Lab3 Patterns: Demo ===");

        var progFactory = new ProgrammingCourseFactory();
        var dbFactory = new DatabasesCourseFactory();

        var lecturer = new Lecturer("Dr. Oleh Sinkevych");
        var assistant = new Assistant("Dr. Mariia Petrenko");
        var mentor = new ExternalMentor("Industry Mentor");

        var groupA = new StudentGroup("FeP-21");
        var groupB = new StudentGroup("FeP-22");

        var lecture1 = progFactory.CreateLecture(new DateTime(2025,10,1,15,5,0), "129", lecturer);
        var practical1 = progFactory.CreatePractical(new DateTime(2025,10,1,13,30,0), "#3", assistant);
        var practical2 = dbFactory.CreatePractical(new DateTime(2025,10,1,13,30,0), "#5", assistant); // same time as practical1 -> conflict

        groupA.AddSession(lecture1);
        groupA.AddSession(practical1);
        groupA.AddSession(practical2);

        var conflicts = groupA.CheckConflicts();
        Console.WriteLine($"Found {conflicts.Count} conflict(s) for {groupA.Sessions.Count} sessions.");
        foreach (var (s1, s2) in conflicts)
            Console.WriteLine($"Conflict between: '{s1.GetInfo()}' and '{s2.GetInfo()}'");

        var cwProg = progFactory.CreateCourseWork(mentor);
        if (cwProg is Lab3_Patterns.Models.Courseworks.GitHubSubmission git)
        {
            var ok = git.SetRepository("https://github.com/example/student-prog-project");
            Console.WriteLine($"Set repo OK? {ok}");
        }
        Console.WriteLine(cwProg.GetInfo());

        try
        {
            var badLecture = progFactory.CreateLecture(new DateTime(2025,10,2,10,0,0), "200", (ICanGiveLecture)mentor);
        }
        catch (InvalidCastException) 
        {
            Console.WriteLine("Cannot cast ExternalMentor to lecturer role (LSP enforced).");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Expected error: {ex.Message}");
        }

        Console.WriteLine("\nGroup schedule:");
        groupA.PrintSchedule();

        Console.WriteLine("\n=== Demo finished ===");
    }
}
