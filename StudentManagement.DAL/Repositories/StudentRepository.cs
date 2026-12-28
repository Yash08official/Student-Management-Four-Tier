using Microsoft.EntityFrameworkCore;
using StudentManagement.DAL.Data;
using StudentManagement.DAL.Entities;
using StudentManagement.DAL.Interfaces;


namespace StudentManagement.DAL.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync(int pageNumber, int pageSize)
        {
            return await _context.Students
                .OrderBy(student => student.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


        public async Task<IEnumerable<Student>> SearchStudentsAsync(string searchTerm)
        {
            return await _context.Students
                .Where(student =>
                    student.Name.Contains(searchTerm) ||
                    student.Email.Contains(searchTerm) ||
                    student.PhoneNumber.Contains(searchTerm))
                .OrderBy(student => student.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> FilterStudentsAsync(
    int? age,
    string? address)
        {
            var query = _context.Students.AsQueryable();

            if (age.HasValue)
            {
                query = query.Where(student => student.Age == age.Value);
            }

            if (!string.IsNullOrWhiteSpace(address))
            {
                query = query.Where(student =>
                    student.Address.Contains(address));
            }

            return await query
                .OrderBy(student => student.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Student>> SortStudentsAsync(
    string sortBy,
    string sortOrder)
        {
            var query = _context.Students.AsQueryable();

            if (sortBy.ToLower() == "name")
            {
                query = sortOrder.ToLower() == "desc"
                    ? query.OrderByDescending(student => student.Name)
                    : query.OrderBy(student => student.Name);
            }
            else if (sortBy.ToLower() == "age")
            {
                query = sortOrder.ToLower() == "desc"
                    ? query.OrderByDescending(student => student.Age)
                    : query.OrderBy(student => student.Age);
            }
            else if (sortBy.ToLower() == "email")
            {
                query = sortOrder.ToLower() == "desc"
                    ? query.OrderByDescending(student => student.Email)
                    : query.OrderBy(student => student.Email);
            }
            else
            {
                query = query.OrderBy(student => student.Id);
            }

            return await query.ToListAsync();
        }

        public async Task<int> GetTotalStudentsCountAsync()
        {
            return await _context.Students.CountAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task AddStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(Student student)
        {
            var existingStudent = await _context.Students.FindAsync(student.Id);

            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Email = student.Email;
                existingStudent.PhoneNumber = student.PhoneNumber;
                existingStudent.Age = student.Age;
                existingStudent.Address = student.Address;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteStudentByIdAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if(student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }
    }
}
