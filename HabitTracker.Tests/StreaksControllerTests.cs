using HabitTracker.Api.Controllers;
using HabitTracker.Api.Dtos;
using HabitTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace HabitTracker.Tests;

public class StreaksControllerTests
{
    [Fact]
    public async Task Get_UnknownHabit_ReturnsNotFound()
    {
        var service = new Mock<IHabitService>();
        service.Setup(s => s.GetStreakAsync(99)).ReturnsAsync((StreakResponse?)null);
        var controller = new StreaksController(service.Object);

        var result = await controller.Get(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Get_KnownHabit_ReturnsStreak()
    {
        var expected = new StreakResponse(1, 5);
        var service = new Mock<IHabitService>();
        service.Setup(s => s.GetStreakAsync(1)).ReturnsAsync(expected);
        var controller = new StreaksController(service.Object);

        var result = await controller.Get(1);

        Assert.Equal(expected, result.Value);
        service.Verify(s => s.GetStreakAsync(1), Times.Once);
    }
}