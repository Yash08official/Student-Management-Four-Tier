
using StudentManagement.DAL.Entities;

namespace StudentManagement.DAL.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync(int pageNumber, int pageSize);

        Task<IEnumerable<Student>> SearchStudentsAsync(string searchTerm);

        Task<IEnumerable<Student>> FilterStudentsAsync(
    int? age,
    string? address);

        Task<IEnumerable<Student>> SortStudentsAsync(
    string sortBy,
    string sortOrder);

        Task<int> GetTotalStudentsCountAsync();

        Task<Student?> GetStudentByIdAsync(int id);

        Task AddStudentAsync(Student student);

        Task UpdateStudentAsync(Student student);

        Task DeleteStudentByIdAsync(int id);
    }
}
