using Lab3_Patterns.Interfaces;
using System.Text.RegularExpressions;

namespace Lab3_Patterns.Models.Courseworks
{
    public class GitHubSubmission : CourseWorkBase
    {
        public string RepoUrl { get; private set; }

        public GitHubSubmission(string title) : base(title) { }

        public bool SetRepository(string url)
        {
            var rx = new Regex(@"^https:\/\/(www\.)?github\.com\/[A-Za-z0-9_.-]+\/[A-Za-z0-9_.-]+\/?$");
            if (rx.IsMatch(url))
            {
                RepoUrl = url;
                return true;
            }
            return false;
        }

        public override string GetInfo()
        {
            return $"GitHubCourseWork: {Title}, Repo: {RepoUrl}, Supervisor: {Supervisor?.Name}";
        }
    }
}
