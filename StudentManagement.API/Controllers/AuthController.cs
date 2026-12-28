using Microsoft.AspNetCore.Mvc;
using StudentManagement.BLL.DTOs;
using StudentManagement.BLL.Interfaces;
using StudentManagement.Common.Helpers;

namespace StudentManagement.API.Controllers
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
        public async Task<IActionResult> RegisterAsync(RegisterDto registerDto)
        {
            var result = await _authService.RegisterAsync(registerDto);

            if (!result)
            {
                return BadRequest(
                    ApiResponseHelper.Failure<object>(
                        "Email is already registered."));
            }

            return Ok(
                ApiResponseHelper.Success(
                    true,
                    "User registered successfully."));
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginDto loginDto)
        {
            var token = await _authService.LoginAsync(loginDto);

            if (token == null)
            {
                return Unauthorized(
                    ApiResponseHelper.Failure<string>(
                        "Invalid email or password."));
            }

            return Ok(
                ApiResponseHelper.Success(
                    token,
                    "Login successful."));
        }
    }
}