using Microsoft.AspNetCore.Identity;
using StudentManagement.BLL.DTOs;
using StudentManagement.BLL.Interfaces;
using StudentManagement.DAL.Entities;
using StudentManagement.DAL.Interfaces;

namespace StudentManagement.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthService(IAuthRepository authRepository, IJwtTokenService jwtTokenService)
        {
            _authRepository = authRepository;
            _passwordHasher = new PasswordHasher<User>();
            _jwtTokenService = jwtTokenService;
        }

        public async Task<bool> RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await _authRepository
                .GetUserByEmailAsync(registerDto.Email);

            if (existingUser != null)
            {
                return false;
            }

            var user = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                registerDto.Password);

            await _authRepository.AddUserAsync(user);

            return true;
        }

        public async Task<string?> LoginAsync(LoginDto loginDto)
        {
            var user = await _authRepository
                .GetUserByEmailAsync(loginDto.Email);

            if (user == null)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginDto.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            // JWT token generation will be implemented next.

            return _jwtTokenService.GenerateToken(user);
        }
    }
}