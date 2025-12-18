using Xunit;
using System;

namespace SmartApp.Tests.Unit;

public class LightLogicTests
{
    [Fact]
    public void Brightness_Clamp_WithinRange()
    {
        var d = new TestLight();
        d.SetBrightness(150);
        Assert.InRange(d.Brightness, 0, 100);
        d.SetBrightness(-10);
        Assert.InRange(d.Brightness, 0, 100);
    }

    class TestLight
    {
        public int Brightness { get; private set; } = 50;
        public void SetBrightness(int v) => Brightness = Math.Clamp(v, 0, 100);
    }
}
