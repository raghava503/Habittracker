using System.Net;
using System.Net.Http.Json;
using HabitTracker.Api.Dtos;

namespace HabitTracker.Tests;

public class HabitsApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static DateOnly TodayInIndia() => DateOnly.FromDateTime(
    TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata")));

    private static async Task<HabitResponse> CreateHabit(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/habits", new { name });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<HabitResponse>())!;
    }

    [Fact]
    public async Task GetHabits_WithoutToken_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/habits");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task PostHabit_ValidName_Returns201WithLocation()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/habits", new { name = "Read 20 minutes" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task PostHabit_EmptyName_Returns400()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/habits", new { name = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetHabit_UnknownId_Returns404()
    {
        var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/api/habits/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetHabit_OwnedByAnotherUser_Returns404()
    {
        var alice = await factory.CreateAuthenticatedClientAsync();
        var bob = await factory.CreateAuthenticatedClientAsync();
        var habit = await CreateHabit(alice, "Alice's private habit");

        var response = await bob.GetAsync($"/api/habits/{habit.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AddCheckIn_SameDayTwice_Returns409()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        var habit = await CreateHabit(client, "Stretch");

        var first = await client.PostAsJsonAsync($"/api/habits/{habit.Id}/checkins", new { });
        var second = await client.PostAsJsonAsync($"/api/habits/{habit.Id}/checkins", new { });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task GetStreak_ThreeConsecutiveDays_ReturnsThree()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        var habit = await CreateHabit(client, "Meditate");
        var today = TodayInIndia();

        foreach (var daysAgo in new[] { 0, 1, 2 })
        {
            var response = await client.PostAsJsonAsync(
                $"/api/habits/{habit.Id}/checkins", new { date = today.AddDays(-daysAgo) });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        var streak = await client.GetFromJsonAsync<StreakResponse>($"/api/habits/{habit.Id}/streak");

        Assert.Equal(3, streak!.CurrentStreak);
    }

    [Fact]
    public async Task DeleteHabit_WithCheckIns_Returns204AndRemovesHabit()
    {
        var client = await factory.CreateAuthenticatedClientAsync();
        var habit = await CreateHabit(client, "Journal");
        await client.PostAsJsonAsync($"/api/habits/{habit.Id}/checkins", new { });

        var delete = await client.DeleteAsync($"/api/habits/{habit.Id}");
        var get = await client.GetAsync($"/api/habits/{habit.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
    [Fact]
public async Task AddCheckIn_ForTomorrow_Returns400()
{
    var client = await factory.CreateAuthenticatedClientAsync();
    var habit = await CreateHabit(client, "Future");

    var response = await client.PostAsJsonAsync($"/api/habits/{habit.Id}/checkins",
        new { date = TodayInIndia().AddDays(1) });

    Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
}
}