using HabitTracker.Api.Data;
using HabitTracker.Api.Dtos;
using HabitTracker.Api.Models;
using Microsoft.EntityFrameworkCore;


namespace HabitTracker.Api.Services;

public class HabitService(AppDb db, TimeProvider time) : IHabitService
{
    public async Task<StreakResponse?> GetStreakAsync(int habitId, int userId)
    {
        var habit = await db.Habits.AsNoTracking()
            .Include(h => h.CheckIns)
            .FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId);

        if (habit is null) return null;

        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        return new StreakResponse(habit.Id, habit.CurrentStreak(today));
    }
}