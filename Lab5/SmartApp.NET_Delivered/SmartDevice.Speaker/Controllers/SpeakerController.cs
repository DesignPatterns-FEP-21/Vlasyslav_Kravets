using Microsoft.AspNetCore.Mvc;
using SmartDevice.Base;

namespace SmartDevice.Speaker.Controllers;

[ApiController]
[Route("/")]
public class SpeakerController : ControllerBase
{
    private static Device device = new Device("Speaker");

    [HttpGet("status")]
    public IActionResult Status() => Ok(new { device = device.Name, isOn = device.IsOn, volume = device.Volume });

    [HttpPost("power/{state}")]
    public IActionResult Power(string state)
    {
        if (state.ToLower() == "on") device.Power(true);
        else if (state.ToLower() == "off") device.Power(false);
        else return BadRequest(new { error = "state must be 'on' or 'off'" });
        return Ok(new { isOn = device.IsOn });
    }

    [HttpPost("volume/{value:int}")]
    public IActionResult SetVolume(int value) { device.SetVolume(value); return Ok(new { volume = device.Volume }); }
}

public class Device : DeviceBase
{
    public int Volume { get; private set; } = 50;
    public Device(string name) : base(name) { }
    public void SetVolume(int v) => Volume = System.Math.Clamp(v, 0, 100);
}
