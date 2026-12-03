using DSWI_T2_ASCANOA_GIANCARLOS.Models;

namespace DSWI_T2_ASCANOA_GIANCARLOS.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetCourses();
    }
}
