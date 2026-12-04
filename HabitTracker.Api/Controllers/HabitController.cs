using HabitTracker.Api.Data;
using HabitTracker.Api.Dtos;
using HabitTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HabitsController(AppDb db) : ControllerBase
{
    [HttpGet]
    public async Task<List<HabitResponse>> GetAll([FromQuery] string? search)
    {
        var query = db.Habits.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(h => h.Name.Contains(search));

        return await query
            .OrderBy(h => h.Name)
            .Select(h => new HabitResponse(h.Id, h.Name, h.CreatedOn, h.CheckIns.Count))
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<HabitResponse>> GetById(int id)
    {
        var habit = await db.Habits.AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HabitResponse(h.Id, h.Name, h.CreatedOn, h.CheckIns.Count))
            .FirstOrDefaultAsync();

        if (habit is null) return NotFound();
        return habit;
    }

    [HttpPost]
    public async Task<ActionResult<HabitResponse>> Create(HabitRequest request)
    {
        var habit = new Habit { Name = request.Name };
        db.Habits.Add(habit);
        await db.SaveChangesAsync();

        var response = new HabitResponse(habit.Id, habit.Name, habit.CreatedOn,0);
        return CreatedAtAction(nameof(GetById), new { id = habit.Id }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, HabitRequest request)
    {
        var habit = await db.Habits.FindAsync(id);
        if (habit is null) return NotFound();

        habit.Name = request.Name;
        await db.SaveChangesAsync();
        return NoContent();
    }

[HttpPost("{id:int}/checkins")]
public async Task<ActionResult<CheckInResponse>> AddCheckIn(int id, CheckInRequest request)
{
    if (!await db.Habits.AnyAsync(h => h.Id == id)) return NotFound();

    var date = request.Date ?? DateOnly.FromDateTime(DateTime.UtcNow);

    if (await db.CheckIns.AnyAsync(c => c.HabitId == id && c.Date == date))
        return Problem(
            title: "Already checked in",
            detail: $"Habit {id} already has a check-in for {date}.",
            statusCode: StatusCodes.Status409Conflict);

    var checkIn = new CheckIn { HabitId = id, Date = date };
    db.CheckIns.Add(checkIn);
    await db.SaveChangesAsync();

    return Created($"/api/habits/{id}/checkins", new CheckInResponse(checkIn.Id, checkIn.Date));
}

[HttpGet("{id:int}/checkins")]
public async Task<ActionResult<List<CheckInResponse>>> GetCheckIns(int id)
{
    if (!await db.Habits.AnyAsync(h => h.Id == id)) return NotFound();

    return await db.CheckIns.AsNoTracking()
        .Where(c => c.HabitId == id)
        .OrderByDescending(c => c.Date)
        .Select(c => new CheckInResponse(c.Id, c.Date))
        .ToListAsync();
}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var habit = await db.Habits.FindAsync(id);
        if (habit is null) return NotFound();

        db.Habits.Remove(habit);
        await db.SaveChangesAsync();
        return NoContent();
    }
}