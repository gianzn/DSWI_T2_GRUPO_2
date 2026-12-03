using DSW1_T2_Grupo2.Data;
using DSW1_T2_Grupo2.Interfaces;
using DSW1_T2_Grupo2.Models;
using Microsoft.EntityFrameworkCore;

namespace DSW1_T2_Grupo2.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        // Lista los estudiantes con sus cursos asignados (solo lectura).
        public async Task<List<Student>> GetStudents()
        {
            return await _context.Students
                .AsNoTracking()
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public async Task RegistrarEstudiante(
            Student estudiante,
            List<int> cursosIds)
        {
            if (estudiante == null)
                throw new ArgumentNullException(nameof(estudiante));

            if (cursosIds == null || cursosIds.Count == 0)
                throw new ArgumentException(
                    "Debe seleccionar al menos un curso.");

            if (cursosIds.Distinct().Count() != cursosIds.Count)
                throw new ArgumentException(
                    "No se permiten cursos duplicados.");

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Registrar estudiante
                _context.Students.Add(estudiante);

                await _context.SaveChangesAsync();

                // Registrar los cursos seleccionados
                foreach (int cursoId in cursosIds)
                {
                    var asignacion = new StudentCourse
                    {
                        StudentId = estudiante.Id,
                        CourseId = cursoId
                    };

                    _context.StudentCourses.Add(asignacion);
                }

                await _context.SaveChangesAsync();

                // Confirmar todas las operaciones
                await transaction.CommitAsync();
            }
            catch
            {
                // Revertir si ocurre cualquier error
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
