using Xunit;
using System;

namespace SmartApp.Tests.Unit;

public class SpeakerLogicTests
{
    [Fact]
    public void Volume_Clamp_WithinRange()
    {
        var d = new TestSpeaker();
        d.SetVolume(200);
        Assert.InRange(d.Volume, 0, 100);
        d.SetVolume(-5);
        Assert.InRange(d.Volume, 0, 100);
    }

    class TestSpeaker
    {
        public int Volume { get; private set; } = 50;
        public void SetVolume(int v) => Volume = Math.Clamp(v, 0, 100);
    }
}
