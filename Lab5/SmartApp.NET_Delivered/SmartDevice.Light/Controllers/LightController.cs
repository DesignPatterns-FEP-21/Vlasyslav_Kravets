using Microsoft.AspNetCore.Mvc;
using SmartDevice.Base;

namespace SmartDevice.Light.Controllers;

[ApiController]
[Route("/")]
public class LightController : ControllerBase
{
    private static Device device = new Device("Light");

    [HttpGet("status")]
    public IActionResult Status() => Ok(new { device = device.Name, isOn = device.IsOn, brightness = device.Brightness });

    [HttpPost("power/{state}")]
    public IActionResult Power(string state)
    {
        if (state.ToLower() == "on") device.Power(true);
        else if (state.ToLower() == "off") device.Power(false);
        else return BadRequest(new { error = "state must be 'on' or 'off'" });
        return Ok(new { isOn = device.IsOn });
    }

    [HttpPost("brightness/{value:int}")]
    public IActionResult SetBrightness(int value) { device.SetBrightness(value); return Ok(new { brightness = device.Brightness }); }
}

public class Device : DeviceBase
{
    public int Brightness { get; private set; } = 50;
    public Device(string name) : base(name) { }
    public void SetBrightness(int v) => Brightness = System.Math.Clamp(v, 0, 100);
}
