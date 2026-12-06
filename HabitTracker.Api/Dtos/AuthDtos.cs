using System.ComponentModel.DataAnnotations;

namespace HabitTracker.Api.Dtos;

public class AuthRequest
{
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = "";

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = "";
}

public record AuthResponse(string Token);