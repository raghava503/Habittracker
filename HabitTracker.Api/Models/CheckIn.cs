namespace HabitTracker.Api.Models;

public class CheckIn
{
    public int Id { get; set; }
    public int HabitId { get; set; }      // foreign key column
    public Habit? Habit { get; set; }     // navigation property
    public DateOnly Date { get; set; }
}