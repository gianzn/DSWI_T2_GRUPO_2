using DSW1_T2_Grupo2.Models;

namespace DSW1_T2_Grupo2.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetCourses();
        Task<Course?> GetCourseById(int id, CancellationToken cancellationToken);
        Task<Course> AddCourse(Course course, CancellationToken cancellationToken);
        Task<Course?> UpdateCourse(Course course, CancellationToken cancellationToken);
    }
}