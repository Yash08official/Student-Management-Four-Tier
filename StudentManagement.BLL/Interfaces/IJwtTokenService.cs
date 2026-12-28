using StudentManagement.DAL.Entities;

namespace StudentManagement.BLL.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(User user);
    }
}