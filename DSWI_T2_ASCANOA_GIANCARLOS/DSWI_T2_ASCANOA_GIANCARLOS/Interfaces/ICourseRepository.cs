using DSW1_T2_Grupo2.Models;
using DSW1_T2_Grupo2.Models;

namespace DSW1_T2_Grupo2.Interfaces
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetCourses();
    }
}

