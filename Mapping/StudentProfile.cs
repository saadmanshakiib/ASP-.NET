using AutoMapper;
using School.Models;
using School.DTOs;

namespace School.Mapping;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        CreateMap<StudentDTO, Student>();
    }
}