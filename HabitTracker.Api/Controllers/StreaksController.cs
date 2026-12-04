using HabitTracker.Api.Dtos;
using HabitTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using HabitTracker.Api.Models;

namespace HabitTracker.Api.Controllers;

[ApiController]
[Route("api/habits/{id:int}/streak")]
public class StreaksController(IHabitService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StreakResponse>> Get(int id)
    {
        var streak = await service.GetStreakAsync(id);
        if (streak is null) return NotFound();
        return streak;
    }
}