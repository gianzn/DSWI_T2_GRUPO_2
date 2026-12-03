using DSW1_T2_Grupo2.Data;
using DSW1_T2_Grupo2.Interfaces;
using DSW1_T2_Grupo2.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW1_T2_Grupo2.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetCourses()
        {
            return await _context.Courses
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

