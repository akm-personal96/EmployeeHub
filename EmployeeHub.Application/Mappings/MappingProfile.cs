using AutoMapper;
using EmployeeHub.Application.DTOs;
using EmployeeHub.Domain.Entities;

namespace EmployeeHub.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();
    }
}
