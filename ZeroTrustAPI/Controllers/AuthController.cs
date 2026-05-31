using Microsoft.AspNetCore.Mvc;
using ZeroTrustAPI.DTOs;
using ZeroTrustAPI.Services;

namespace ZeroTrustAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (result == null)
                return BadRequest("Kullanici olusturulamadi veya zaten mevcut.");
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown";
            var result = await _authService.LoginAsync(dto, ipAddress, dto.DeviceInfo);
            if (result == null)
                return Unauthorized("Email veya sifre hatali.");
            return Ok(result);
        }
    }
}