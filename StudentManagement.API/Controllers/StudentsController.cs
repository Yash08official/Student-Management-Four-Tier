using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.BLL.DTOs;
using StudentManagement.BLL.Interfaces;
using StudentManagement.Common.Helpers;

namespace StudentManagement.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudentsAsync(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 5)
        {
            if (pageNumber < 1)
            {
                return BadRequest(
                    ApiResponseHelper.Failure<PagedResultDto<StudentDto>>(
                        "Page number must be greater than 0."));
            }

            if (pageSize < 1)
            {
                return BadRequest(
                    ApiResponseHelper.Failure<PagedResultDto<StudentDto>>(
                        "Page size must be greater than 0."));
            }

            if (pageSize > 100)
            {
                return BadRequest(
                    ApiResponseHelper.Failure<PagedResultDto<StudentDto>>(
                        "Page size cannot be greater than 100."));
            }

            var students = await _studentService.GetAllStudentsAsync(
                pageNumber,
                pageSize);

            return Ok(ApiResponseHelper.Success(
    students,
    "Students retrieved successfully."));
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchStudentsAsync(
    [FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return BadRequest(
    ApiResponseHelper.Failure<IEnumerable<StudentDto>>(
        "Search term cannot be empty."));
            }

            var students = await _studentService.SearchStudentsAsync(searchTerm);

            return Ok(ApiResponseHelper.Success(
    students,
    "Students found successfully."));
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterStudentsAsync(
    [FromQuery] int? age,
    [FromQuery] string? address)
        {
            if (!age.HasValue && string.IsNullOrWhiteSpace(address))
            {
                return BadRequest(
                    ApiResponseHelper.Failure<IEnumerable<StudentDto>>(
                        "Please provide at least one filter."));
            }

            var students = await _studentService.FilterStudentsAsync(age, address);

            return Ok(ApiResponseHelper.Success(
                students,
                "Students filtered successfully."));
        }


        [HttpGet("sort")]
        public async Task<IActionResult> SortStudentsAsync(
    [FromQuery] string sortBy = "name",
    [FromQuery] string sortOrder = "asc")
        {
            var allowedColumns = new[] { "name", "age", "email" };

            if (!allowedColumns.Contains(sortBy.ToLower()))
            {
                return BadRequest(
                    ApiResponseHelper.Failure<IEnumerable<StudentDto>>(
                        "Invalid sortBy value. Use name, age or email."));
            }

            if (sortOrder.ToLower() != "asc" && sortOrder.ToLower() != "desc")
            {
                return BadRequest(
                    ApiResponseHelper.Failure<IEnumerable<StudentDto>>(
                        "Invalid sortOrder value. Use asc or desc."));
            }

            var students = await _studentService.SortStudentsAsync(sortBy, sortOrder);

            return Ok(ApiResponseHelper.Success(
                students,
                "Students sorted successfully."));
        }

        [HttpGet("{id}", Name = "GetStudentById")]
        public async Task<IActionResult> GetStudentByIdAsync(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound(
                    ApiResponseHelper.Failure<StudentDto>(
                        "Student not found."));
            }

            return Ok(
                ApiResponseHelper.Success(
                    student,
                    "Student retrieved successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddStudentAsync(StudentCreateDto student)
        {
            var studentId = await _studentService.AddStudentAsync(student);

            var createdStudent = await _studentService.GetStudentByIdAsync(studentId);

            return CreatedAtRoute(
                "GetStudentById",
                new { id = studentId },
                ApiResponseHelper.Success(
                    createdStudent,
                    "Student created successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentAsync(
    int id,
    StudentCreateDto student)
        {
            var existingStudent = await _studentService.GetStudentByIdAsync(id);

            if (existingStudent == null)
            {
                return NotFound(
                    ApiResponseHelper.Failure<StudentDto>(
                        "Student not found."));
            }

            await _studentService.UpdateStudentAsync(id, student);

            var updatedStudent = await _studentService.GetStudentByIdAsync(id);

            return Ok(ApiResponseHelper.Success(
                updatedStudent,
                "Student updated successfully."));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentByIdAsync(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound(
                    ApiResponseHelper.Failure<StudentDto>(
                        "Student not found."));
            }

            await _studentService.DeleteStudentByIdAsync(id);

            return Ok(
                ApiResponseHelper.Success<StudentDto>(
                    null!,
                    "Student deleted successfully."));
        }


    }
}
