using KochetovStreaming.Dtos;
using KochetovStreaming.Models;
using KochetovStreaming.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace KochetovStreaming.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _users;
    private readonly TokenService _tokens;
    private readonly IPasswordHasher<User> _hasher;

    public AuthController(IUserService users, TokenService tokens, IPasswordHasher<User> hasher)
    {
        _users = users;
        _tokens = tokens;
        _hasher = hasher;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (await _users.UsernameExistsAsync(dto.Username))
            return Conflict("Пользователь с таким именем уже существует");
        if (await _users.EmailExistsAsync(dto.Email))
            return Conflict("Почта уже занята");
        if (!await _users.SubscriptionExistsAsync(dto.SubscriptionId))
            return BadRequest("Тариф не найден");

        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            Role = "User",
            SubscriptionId = dto.SubscriptionId
        };
        user.PswdHash = _hasher.HashPassword(user, dto.Password);

        await _users.CreateAsync(user);
        return StatusCode(201, new { user.Username, user.Email, user.Role });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _users.GetByUsernameAsync(dto.Username);
        if (user is null ||
            _hasher.VerifyHashedPassword(user, user.PswdHash, dto.Password) == PasswordVerificationResult.Failed)
            return Unauthorized("Неверное имя пользователя или пароль");

        return Ok(new
        {
            token = _tokens.CreateUserToken(user),
            username = user.Username,
            role = user.Role
        });
    }
}
