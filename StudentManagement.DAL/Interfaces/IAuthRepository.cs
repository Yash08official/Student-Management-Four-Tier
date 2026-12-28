

using StudentManagement.DAL.Entities;

namespace StudentManagement.DAL.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);

        Task AddUserAsync(User user);
    }
}
