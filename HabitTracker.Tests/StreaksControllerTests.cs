using System.Security.Claims;
using HabitTracker.Api.Controllers;
using HabitTracker.Api.Dtos;
using HabitTracker.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Moq;

namespace HabitTracker.Tests;

public class StreaksControllerTests
{
    private static StreaksController CreateController(IHabitService service, int userId = 1) =>
        new(service)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()) }, "test"))
                }
            }
        };

    [Fact]
    public async Task Get_UnknownHabit_ReturnsNotFound()
    {
        var service = new Mock<IHabitService>();
        service.Setup(s => s.GetStreakAsync(99, 1)).ReturnsAsync((StreakResponse?)null);
        var controller = CreateController(service.Object);

        var result = await controller.Get(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Get_KnownHabit_ReturnsStreakForTheSignedInUser()
    {
        var expected = new StreakResponse(1, 5);
        var service = new Mock<IHabitService>();
        service.Setup(s => s.GetStreakAsync(1, 7)).ReturnsAsync(expected);
        var controller = CreateController(service.Object, userId: 7);

        var result = await controller.Get(1);

        Assert.Equal(expected, result.Value);
        service.Verify(s => s.GetStreakAsync(1, 7), Times.Once);
    }
}