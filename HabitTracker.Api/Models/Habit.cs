namespace HabitTracker.Api.Models;

public class Habit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public List<CheckIn> CheckIns { get; set; } = new();
    public int UserId {get; set;}
    public AppUser? User {get; set;}
 public int CurrentStreak(DateOnly today)
 {
    var days = CheckIns.Select(c => c.Date).ToHashSet();
    var day = days.Contains(today) ? today : today.AddDays(-1);

    var streak = 0;
    while (days.Contains(day))
    {
        streak++;
        day = day.AddDays(-1);
    }
    return streak;
 }


}
