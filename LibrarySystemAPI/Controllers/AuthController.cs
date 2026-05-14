using LibrarySystem.Api.DTO.Request;
using LibrarySystem.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IJwtTokenService _jwtTokenService;

        public AuthController(IJwtTokenService jwtTokenService)
        {
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto request)
        {
            // Demo credentials. In a real system these would be checked against a user store with hashed passwords.
            if (request.Username != "admin" || request.Password != "admin")
            {
                return Unauthorized(new { Message = "Invalid username or password" });
            }

            var result = _jwtTokenService.GenerateToken(request.Username, "Admin");

            return Ok(new
            {
                Message = "Login successful",
                Token = result.Token,
                ExpiresAt = result.ExpiresAt
            });
        }
    }
}
