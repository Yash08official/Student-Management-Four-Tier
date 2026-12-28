using StudentManagement.BLL.DTOs;
using StudentManagement.DAL.Entities;

namespace StudentManagement.BLL.Interfaces
{
    public interface IStudentService
    {
        Task<PagedResultDto<StudentDto>> GetAllStudentsAsync(int pageNumber, int pageSize);

        Task<IEnumerable<StudentDto>> SearchStudentsAsync(string searchTerm);

        Task<IEnumerable<StudentDto>> FilterStudentsAsync(
    int? age,
    string? address);

        Task<IEnumerable<StudentDto>> SortStudentsAsync(
    string sortBy,
    string sortOrder);

        Task<StudentDto?> GetStudentByIdAsync(int id);

        Task<int> AddStudentAsync(StudentCreateDto student);

        Task UpdateStudentAsync(int id, StudentCreateDto student);

        Task DeleteStudentByIdAsync(int id);
    }
}