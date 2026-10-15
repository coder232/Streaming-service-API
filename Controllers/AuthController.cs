using KochetovStreaming.Models;
using KochetovStreaming.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KochetovStreaming.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TokenService _tokens;

        public AuthController(AppDbContext db, TokenService tokens)
        {
            _db = db;
            _tokens = tokens;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
                return Conflict("Пользователь с таким именем уже существует");
            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                return Conflict("Почта уже занята");
            if (!await _db.Subscriptions.AnyAsync(s => s.Id == dto.SubscriptionId))
                return BadRequest("Тариф не найден");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PswdHash = PasswordHasher.Hash(dto.Password),
                Role = "User",
                SubscriptionId = dto.SubscriptionId
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return StatusCode(201, new { user.Username, user.Email, user.Role });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
            if (user is null || !PasswordHasher.Verify(dto.Password, user.PswdHash))
                return Unauthorized("Неверное имя пользователя или пароль");

            return Ok(new
            {
                token = _tokens.CreateUserToken(user),
                username = user.Username,
                role = user.Role,
                expiresInMinutes = _tokens.ExpireMinutes
            });
        }
    }
}
