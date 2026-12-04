namespace HabitTracker.Api.Models;

public class Habit
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
   public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public List<CheckIn> CheckIns { get; set; } = new();
}