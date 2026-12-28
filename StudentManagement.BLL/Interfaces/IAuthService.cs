using StudentManagement.BLL.DTOs;

namespace StudentManagement.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDto registerDto);

        Task<string?> LoginAsync(LoginDto loginDto);
    }
}