using HabitTracker.Api.Dtos;

namespace HabitTracker.Api.Services;
 public interface IHabitService
{
    Task<StreakResponse?> GetStreakAsync(int habitId, int userId);
}