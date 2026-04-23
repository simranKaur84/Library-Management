using LibraryManagementApiEF.Dtos.Auth;
using LibraryManagementApiEF.Exceptions;
using LibraryManagementApiEF.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name) ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Name, email and password are required." });
            }

            var result = await _authService.RegisterAsync(dto);
            if (result == null)
                return Conflict(new { message = "A user with this email already exists." });

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { message = "Email and password are required." });

            var result = await _authService.LoginAsync(dto);
            if (result == null)
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("external-login")]  // ✅ Added
        public async Task<ActionResult<AuthResponseDto>> ExternalLogin(ExternalLoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest(new { message = "Email is required." });

            if (string.IsNullOrWhiteSpace(dto.Provider))
                return BadRequest(new { message = "Provider is required." });

            if (string.IsNullOrWhiteSpace(dto.Name))
                dto.Name = dto.Email; // fallback if provider didn't return a name

            var result = await _authService.ExternalLoginAsync(dto);
            if (result == null)
                throw new UnauthorizedLibraryAccessException("External Authentication Failed");

            return Ok(result);
        }
    }
}