using DSW1_T2_Grupo2.Dtos;
using DSW1_T2_Grupo2.Services;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_Grupo2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly CourseService _courseService;

    public CoursesController(CourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourseDto>>> GetCourses()
    {
        return Ok(await _courseService.GetCourses());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseDto>> GetCourse(int id, CancellationToken cancellationToken)
    {
        var course = await _courseService.GetCourseById(id, cancellationToken);
        if (course is null)
            return NotFound(new { message = $"No se encontró el curso con ID {id}." });

        return Ok(course);
    }

    [HttpPost]
    public async Task<ActionResult<CourseDto>> CreateCourse(
        CourseRequest request, CancellationToken cancellationToken)
    {
        var course = await _courseService.AddCourse(request, cancellationToken);
        return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CourseDto>> UpdateCourse(
        int id, CourseRequest request, CancellationToken cancellationToken)
    {
        var course = await _courseService.UpdateCourse(id, request, cancellationToken);
        if (course is null)
            return NotFound(new { message = $"No se encontró el curso con ID {id}." });

        return Ok(course);
    }
}
