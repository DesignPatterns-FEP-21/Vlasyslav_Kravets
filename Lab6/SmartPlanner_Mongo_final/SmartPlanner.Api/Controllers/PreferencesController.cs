using Microsoft.AspNetCore.Mvc;
using SmartPlanner.Api.Domain.Models;
using SmartPlanner.Api.Services.Planner;

namespace SmartPlanner.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PreferencesController : ControllerBase
{
    private readonly IPlanRepository _repo;
    public PreferencesController(IPlanRepository repo) => _repo = repo;

    [HttpGet("{userId}")]
    public async Task<IActionResult> Get(string userId)
    {
        var pref = await _repo.GetPreferenceAsync(userId);
        if (pref == null) return NotFound();
        return Ok(pref);
    }

    [HttpPost("{userId}")]
    public async Task<IActionResult> Upsert(string userId, [FromBody] UserPreference pref)
    {
        pref.UserId = userId;
        await _repo.UpsertPreferenceAsync(pref);
        return Ok(pref);
    }
}
