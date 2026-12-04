using HabitTracker.Api.Models;

namespace HabitTracker.Tests;

public class HabitStreakTests
{
    private static readonly DateOnly Today = new(2026, 12, 10);

    private static Habit HabitWith(params int[] daysAgo) => new()
    {
        Name = "Test",
        CheckIns = daysAgo.Select(d => new CheckIn { Date = Today.AddDays(-d) }).ToList()
    };

    [Fact]
    public void CurrentStreak_NoCheckIns_ReturnsZero() =>
        Assert.Equal(0, HabitWith().CurrentStreak(Today));

    [Fact]
    public void CurrentStreak_CheckedInToday_ReturnsOne() =>
        Assert.Equal(1, HabitWith(0).CurrentStreak(Today));

    [Theory]
    [InlineData(new[] { 0, 1, 2 }, 3)]   // three days in a row including today
    [InlineData(new[] { 1, 2, 3 }, 3)]   // not checked in yet today, streak still alive
    [InlineData(new[] { 0, 1, 3 }, 2)]   // a gap breaks the streak
    [InlineData(new[] { 2, 3 }, 0)]      // missed yesterday, so the streak is over
    public void CurrentStreak_ConsecutiveDays_AreCounted(int[] daysAgo, int expected) =>
        Assert.Equal(expected, HabitWith(daysAgo).CurrentStreak(Today));
}