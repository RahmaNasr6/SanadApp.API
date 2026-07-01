using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sanad.BLL.Interfaces;
using Sanad.Core.DTOs;

namespace SanadApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            var result = await _authService.RegisterAsync(model);
            if (!result.IsAuthenticated)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var result = await _authService.LoginAsync(model);
            if (!result.IsAuthenticated)
                return Unauthorized(result);

            return Ok(result);
        }

        [Authorize] //(Roles = "Admin")
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            var result = await _authService.LogoutAsync(token);

            if (!result)
                return BadRequest(new { message = "فشل تسجيل الخروج" });

            return Ok(new { message = "تم تسجيل الخروج بنجاح" });
        }
    }
}
