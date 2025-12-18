using Microsoft.AspNetCore.Mvc;
using SmartDevice.Base;

namespace SmartDevice.Curtains.Controllers;

[ApiController]
[Route("/")]
public class CurtainsController : ControllerBase
{
    private static Device device = new Device("Curtains");

    [HttpGet("status")]
    public IActionResult Status() => Ok(new { device = device.Name, isOn = device.IsOn, position = device.Position });

    [HttpPost("power/{state}")]
    public IActionResult Power(string state)
    {
        if (state.ToLower() == "on") device.Power(true);
        else if (state.ToLower() == "off") device.Power(false);
        else return BadRequest(new { error = "state must be 'on' or 'off'" });
        return Ok(new { isOn = device.IsOn });
    }

    [HttpPost("position/{value:int}")]
    public IActionResult SetPosition(int value) { device.SetPosition(value); return Ok(new { position = device.Position }); }

    [HttpPost("open")]
    public IActionResult Open() { device.SetPosition(100); return Ok(new { position = device.Position }); }

    [HttpPost("close")]
    public IActionResult Close() { device.SetPosition(0); return Ok(new { position = device.Position }); }
}

public class Device : DeviceBase
{
    public int Position { get; private set; } = 0;
    public Device(string name) : base(name) { }
    public void SetPosition(int p) => Position = System.Math.Clamp(p, 0, 100);
}
