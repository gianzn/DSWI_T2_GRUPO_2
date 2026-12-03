using AutoMapper;
using DSW1_T2_Grupo2.Dtos;
using DSW1_T2_Grupo2.Interfaces;
using DSW1_T2_Grupo2.Models;

namespace DSW1_T2_Grupo2.Services;

public class CourseService
{
    private readonly ICourseRepository _repository;
    private readonly IMapper _mapper;

    public CourseService(ICourseRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<CourseDto>> GetCourses()
    {
        var courses = await _repository.GetCourses();
        return _mapper.Map<List<CourseDto>>(courses.OrderBy(course => course.Id));
    }

    public async Task<CourseDto?> GetCourseById(int id, CancellationToken cancellationToken)
    {
        var course = await _repository.GetCourseById(id, cancellationToken);
        return course is null ? null : _mapper.Map<CourseDto>(course);
    }

    public async Task<CourseDto> AddCourse(CourseRequest request, CancellationToken cancellationToken)
    {
        var course = _mapper.Map<Course>(request);
        var createdCourse = await _repository.AddCourse(course, cancellationToken);
        return _mapper.Map<CourseDto>(createdCourse);
    }

    public async Task<CourseDto?> UpdateCourse(int id, CourseRequest request, CancellationToken cancellationToken)
    {
        var course = _mapper.Map<Course>(request);
        course.Id = id;
        var updatedCourse = await _repository.UpdateCourse(course, cancellationToken);
        return updatedCourse is null ? null : _mapper.Map<CourseDto>(updatedCourse);
    }
}
