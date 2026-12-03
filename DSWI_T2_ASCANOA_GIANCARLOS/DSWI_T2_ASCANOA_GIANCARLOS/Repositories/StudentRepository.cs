using DSWI_T2_ASCANOA_GIANCARLOS.Data;
using DSWI_T2_ASCANOA_GIANCARLOS.Interfaces;
using DSWI_T2_ASCANOA_GIANCARLOS.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_ASCANOA_GIANCARLOS.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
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
