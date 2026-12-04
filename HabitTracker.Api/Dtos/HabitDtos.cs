using System.ComponentModel.DataAnnotations;

namespace HabitTracker.Api.Dtos;

public class HabitRequest
{
    [Required, StringLength(60)]
    public string Name { get; set; } = "";
}

public record HabitResponse(int Id, string Name, DateTime CreatedOn, int CheckInsCount);

public class CheckInRequest
{
    public DateOnly? Date { get; set; }   // optional: defaults to today
}

public record CheckInResponse(int Id, DateOnly Date);

public record StreakResponse(int HabitId, int CurrentStreak);