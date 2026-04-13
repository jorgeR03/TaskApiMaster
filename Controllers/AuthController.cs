using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;
using TaskApi.Services;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtService   _jwt;

        public AuthController(AppDbContext db, JwtService jwt)
        {
            _db  = db;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            bool existe = await _db.Users.AnyAsync(u => u.Username.ToLower() == request.Username.ToLower());
            if (existe)
                return Conflict(new { message = "El usuario ya existe." });

            var user = new User
            {
                Username = request.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 11)
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Register), new { message = "Usuario registrado correctamente.", username = user.Username });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _db.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == request.Username.ToLower());

            if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
                return Unauthorized(new { message = "Usuario o contrasena incorrectos." });

            var (token, expires) = _jwt.GenerateToken(user);

            return Ok(new LoginResponse
            {
                Token    = token,
                Username = user.Username,
                Expires  = expires
            });
        }

        [HttpGet("generar-hash")]
        public IActionResult GenerarHash([FromQuery] string password)
        {
            return Ok(new { password, hash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11) });
        }
    }
}
