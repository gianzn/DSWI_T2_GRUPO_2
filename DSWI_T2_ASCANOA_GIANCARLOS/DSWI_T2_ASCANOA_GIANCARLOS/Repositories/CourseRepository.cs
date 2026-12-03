using DSWI_T2_ASCANOA_GIANCARLOS.Data;
using DSWI_T2_ASCANOA_GIANCARLOS.Interfaces;
using DSWI_T2_ASCANOA_GIANCARLOS.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_ASCANOA_GIANCARLOS.Repositories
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

