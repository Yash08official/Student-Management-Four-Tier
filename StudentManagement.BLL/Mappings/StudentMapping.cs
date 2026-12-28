using StudentManagement.BLL.DTOs;
using StudentManagement.DAL.Entities;

namespace StudentManagement.BLL.Mappings
{
    public static class StudentMapping
    {
        public static Student ToEntity(StudentCreateDto dto)
        {
            return new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address
            };
        }

        public static StudentDto ToDto(Student student)
        {
            return new StudentDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                PhoneNumber = student.PhoneNumber,
                Address = student.Address
            };
        }
    }
}
