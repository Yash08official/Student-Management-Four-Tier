
using AutoMapper;
using StudentManagement.BLL.DTOs;
using StudentManagement.DAL.Entities;

namespace StudentManagement.BLL.Mappings
{
    public class StudentMappingProfile : Profile
    {
        public StudentMappingProfile()
        {
            CreateMap<Student, StudentDto>();
            CreateMap<StudentCreateDto, Student>();
        }
    }
}
