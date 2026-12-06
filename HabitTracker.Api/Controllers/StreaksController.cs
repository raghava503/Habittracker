using HabitTracker.Api.Dtos;
using HabitTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using HabitTracker.Api.Models;
using Microsoft.AspNetCore.Authorization;
using HabitTracker.Api.Extensions;

namespace HabitTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/habits/{id:int}/streak")]
public class StreaksController(IHabitService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StreakResponse>> Get(int id)
    {
        var streak = await service.GetStreakAsync(id, User.GetUserId());
        if (streak is null) return NotFound();
        return streak;
    }
}