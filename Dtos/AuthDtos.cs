using System.ComponentModel.DataAnnotations;

namespace KochetovStreaming.Dtos;

//public record RegisterDto(
//    [Required] string Username,
//    [Required, EmailAddress] string Email,
//    [Required, MinLength(6)] string Password,
//    int SubscriptionId);

//public record LoginDto(
//    [Required] string Username,
//    [Required] string Password);

public class RegisterDto
{
    [Required]
    public string Username { get; init; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;
    [Required, MinLength(6)]
    public string Password { get; init; } = string.Empty;
    public int SubscriptionId { get; init; }
}

public class LoginDto
{
    [Required] public string Username { get; init; } = string.Empty;
    [Required] public string Password { get; init; } = string.Empty;
}