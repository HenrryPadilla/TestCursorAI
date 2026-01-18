using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FacturasAPI.Data;
using FacturasAPI.DTOs;
using FacturasAPI.Services;

namespace FacturasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtService _jwtService;

        public LoginController(ApplicationDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Username == request.Username);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
            {
                return Unauthorized(new { message = "Usuario o contraseña incorrectos" });
            }

            var token = _jwtService.GenerateToken(usuario);
            var expirationMinutes = int.Parse(Request.HttpContext.RequestServices
                .GetRequiredService<IConfiguration>()["Jwt:ExpirationMinutes"] ?? "60");

            var response = new LoginResponse
            {
                Token = token,
                Username = usuario.Username,
                Expiration = DateTime.UtcNow.AddMinutes(expirationMinutes)
            };

            return Ok(response);
        }
    }
}
