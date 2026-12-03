using AutoMapper;
using DSW1_T2_Grupo2.Dtos;
using DSW1_T2_Grupo2.Models;

namespace DSW1_T2_Grupo2.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Course, CourseDto>();
        CreateMap<CourseRequest, Course>()
            .ForMember(course => course.Id, options => options.Ignore())
            .ForMember(course => course.StudentCourses, options => options.Ignore())
            .ForMember(course => course.Name, options => options.MapFrom(request => request.Name.Trim()));
    }
}
