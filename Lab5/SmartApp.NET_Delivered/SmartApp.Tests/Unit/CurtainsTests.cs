using Xunit;

namespace SmartApp.Tests.Unit;

public class CurtainsLogicTests
{
    [Fact]
    public void Position_Clamp_WithinRange()
    {
        var d = new TestCurtains();
        d.SetPosition(120);
        Assert.InRange(d.Position, 0, 100);
        d.SetPosition(-20);
        Assert.InRange(d.Position, 0, 100);
    }

    class TestCurtains
    {
        public int Position { get; private set; } = 0;
        public void SetPosition(int p) => Position = System.Math.Clamp(p, 0, 100);
    }
}
