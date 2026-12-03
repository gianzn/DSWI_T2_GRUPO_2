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

        public async Task<Course?> GetCourseById(int id, CancellationToken cancellationToken)
        {
            return await _context.Courses
                .AsNoTracking()
                .FirstOrDefaultAsync(course => course.Id == id, cancellationToken);
        }

        public async Task<Course> AddCourse(Course course, CancellationToken cancellationToken)
        {
            await _context.Courses.AddAsync(course, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return course;
        }

        public async Task<Course?> UpdateCourse(Course course, CancellationToken cancellationToken)
        {
            var existingCourse = await _context.Courses.FindAsync([course.Id], cancellationToken);
            if (existingCourse is null)
                return null;

            existingCourse.Name = course.Name;
            existingCourse.Credit = course.Credit;
            existingCourse.Description = course.Description;

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                return existingCourse;
            }
            catch (DbUpdateConcurrencyException)
            {
                // El curso pudo eliminarse después de la consulta.
                _context.Entry(existingCourse).State = EntityState.Detached;
                return null;
            }
        }
    }
}

