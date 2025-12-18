using Xunit;
using Lab3_Patterns.Models.Courseworks;
using Lab3_Patterns.Models.Teachers;

namespace Lab3_Patterns.Tests
{
    public class CourseworkTests
    {
        [Fact]
        public void OnlineSubmission_CanSubmitFile()
        {
            var cw = new OnlineSubmission("Test Online CW");
            cw.Submit("file.pdf");
            Assert.True(cw.IsSubmitted);
            Assert.Equal("file.pdf", cw.SubmittedFileName);
        }

        [Fact]
        public void GitHubSubmission_ValidatesUrl()
        {
            var cw = new GitHubSubmission("Repo CW");
            var ok = cw.SetRepository("https://github.com/student/repo");
            Assert.True(ok);
            Assert.Contains("student/repo", cw.GetInfo());
        }

        [Fact]
        public void OralDefense_CanBeMarkedDefended()
        {
            var cw = new OralDefense("Defense");
            cw.MarkDefended();
            Assert.Contains("Defended: True", cw.GetInfo());
        }
    }
}
