using System.Net;
using System.Net.Http.Json;
using HabitTracker.Api.Dtos;

namespace HabitTracker.Tests;

public class HabitsApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private async Task<HabitResponse> CreateHabit(string name)
    {
        var response = await _client.PostAsJsonAsync("/api/habits", new { name });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<HabitResponse>())!;
    }

    [Fact]
    public async Task PostHabit_ValidName_Returns201WithLocation()
    {
        var response = await _client.PostAsJsonAsync("/api/habits", new { name = "Read 20 minutes" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task PostHabit_EmptyName_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/habits", new { name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetHabit_UnknownId_Returns404()
    {
        var response = await _client.GetAsync("/api/habits/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AddCheckIn_SameDayTwice_Returns409()
    {
        var habit = await CreateHabit("Stretch");

        var first = await _client.PostAsJsonAsync($"/api/habits/{habit.Id}/checkins", new { });
        var second = await _client.PostAsJsonAsync($"/api/habits/{habit.Id}/checkins", new { });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task GetStreak_ThreeConsecutiveDays_ReturnsThree()
    {
        var habit = await CreateHabit("Meditate");
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        foreach (var daysAgo in new[] { 0, 1, 2 })
        {
            var response = await _client.PostAsJsonAsync(
                $"/api/habits/{habit.Id}/checkins", new { date = today.AddDays(-daysAgo) });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        var streak = await _client.GetFromJsonAsync<StreakResponse>($"/api/habits/{habit.Id}/streak");

        Assert.Equal(3, streak!.CurrentStreak);
    }

    [Fact]
    public async Task DeleteHabit_WithCheckIns_Returns204AndRemovesHabit()
    {
        var habit = await CreateHabit("Journal");
        await _client.PostAsJsonAsync($"/api/habits/{habit.Id}/checkins", new { });

        var delete = await _client.DeleteAsync($"/api/habits/{habit.Id}");
        var get = await _client.GetAsync($"/api/habits/{habit.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}