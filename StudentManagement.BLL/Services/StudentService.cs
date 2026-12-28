
using AutoMapper;
using StudentManagement.BLL.DTOs;
using StudentManagement.BLL.Interfaces;
using StudentManagement.DAL.Entities;
using StudentManagement.DAL.Interfaces;

namespace StudentManagement.BLL.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IMapper _mapper;

        public StudentService(IStudentRepository studentRepository, IMapper mapper)
        {
            _studentRepository = studentRepository;
            _mapper = mapper;
        }

        public async Task<PagedResultDto<StudentDto>> GetAllStudentsAsync(int pageNumber, int pageSize)
        {
            var totalRecords = await _studentRepository.GetTotalStudentsCountAsync();

            var students = await _studentRepository.GetAllStudentsAsync(pageNumber, pageSize);

            var studentDtos = _mapper.Map<IEnumerable<StudentDto>>(students);

            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            return new PagedResultDto<StudentDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                HasNextPage = pageNumber < totalPages,
                HasPreviousPage = pageNumber > 1,
                Data = studentDtos
            };
        }

        public async Task<IEnumerable<StudentDto>> SearchStudentsAsync(string searchTerm)
        {
            var students = await _studentRepository.SearchStudentsAsync(searchTerm);

            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<IEnumerable<StudentDto>> FilterStudentsAsync(
    int? age,
    string? address)
        {
            var students = await _studentRepository.FilterStudentsAsync(age, address);

            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<IEnumerable<StudentDto>> SortStudentsAsync(
    string sortBy,
    string sortOrder)
        {
            var students = await _studentRepository.SortStudentsAsync(sortBy, sortOrder);

            return _mapper.Map<IEnumerable<StudentDto>>(students);
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            var student = await _studentRepository.GetStudentByIdAsync(id);

            if (student == null)
            {
                return null;
            }

            return _mapper.Map<StudentDto>(student);
        }

        public async Task<int> AddStudentAsync(StudentCreateDto student)
        {
            var studentEntity = _mapper.Map<Student>(student);

            await _studentRepository.AddStudentAsync(studentEntity);

            return studentEntity.Id;
        }

        public async Task UpdateStudentAsync(int id, StudentCreateDto student)
        {
            var studentEntity = _mapper.Map<Student>(student);

            studentEntity.Id = id;

            await _studentRepository.UpdateStudentAsync(studentEntity);
        }

        public async Task DeleteStudentByIdAsync(int id)
        {
            await _studentRepository.DeleteStudentByIdAsync(id);
        }
    }
}
