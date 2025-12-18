using System;
using Lab3_Patterns.Interfaces;

namespace Lab3_Patterns.Models.Courseworks
{
    public class OnlineSubmission : CourseWorkBase
    {
        public bool IsSubmitted { get; private set; } = false;
        public string SubmittedFileName { get; private set; }

        public OnlineSubmission(string title) : base(title) { }

        public void Submit(string filename)
        {
            SubmittedFileName = filename;
            IsSubmitted = true;
        }

        public override string GetInfo()
        {
            return $"OnlineCourseWork: {Title}, Submitted: {IsSubmitted}, File: {SubmittedFileName}, Supervisor: {Supervisor?.Name}";
        }
    }
}
