using DSW1_T2_Grupo2.Interfaces;
using DSW1_T2_Grupo2.Models;
using DSW1_T2_Grupo2.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DSW1_T2_Grupo2.Controllers
{
    public class StudentController : Controller
    {
        // Códigos de error de SQL Server que interesan al formulario.
        private const int SqlUniqueConstraintViolation = 2627;
        private const int SqlUniqueIndexViolation = 2601;
        private const int SqlForeignKeyViolation = 547;

        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly ILogger<StudentController> _logger;

        // Los repositorios llegan por inyección de dependencias (registrados en Program.cs).
        public StudentController(
            IStudentRepository studentRepository,
            ICourseRepository courseRepository,
            ILogger<StudentController> logger)
        {
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
            _logger = logger;
        }

        // GET: /Student
        // Muestra los estudiantes registrados con sus cursos.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var students = await _studentRepository.GetStudents();
            return View(students);
        }

        // GET: /Student/Create
        // Consulta los cursos y muestra el formulario vacío.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new StudentViewModel();
            await LoadCoursesAsync(model);
            return View(model);
        }

        // POST: /Student/Create
        // Recibe los datos del estudiante y los IDs de los cursos marcados,
        // los valida y llama al repositorio, que guarda todo en una sola transacción.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Se vuelven a cargar los cursos; los checkboxes marcados se conservan.
                await LoadCoursesAsync(model);
                return View(model);
            }

            var estudiante = new Student
            {
                Name = model.Name.Trim(),
                DateOfBirth = model.DateOfBirth!.Value,
                Email = model.Email.Trim().ToLowerInvariant()
            };

            try
            {
                await _studentRepository.RegistrarEstudiante(estudiante, model.SelectedCourseIds);

                TempData["SuccessMessage"] =
                    $"Estudiante \"{estudiante.Name}\" registrado correctamente con " +
                    $"{model.SelectedCourseIds.Count} curso(s).";

                // Patrón Post-Redirect-Get: evita que al recargar se registre dos veces.
                return RedirectToAction(nameof(Create));
            }
            catch (DbUpdateException ex) when (IsSqlError(ex, SqlUniqueConstraintViolation, SqlUniqueIndexViolation))
            {
                ModelState.AddModelError(nameof(model.Email),
                    "Ya existe un estudiante registrado con este correo.");
            }
            catch (DbUpdateException ex) when (IsSqlError(ex, SqlForeignKeyViolation))
            {
                _logger.LogWarning(ex, "Curso inexistente al registrar {Email}. Transacción revertida.", estudiante.Email);
                ModelState.AddModelError(string.Empty,
                    "Uno de los cursos seleccionados no existe. No se guardó ningún dato (la transacción fue revertida).");
            }
            catch (ArgumentException ex)
            {
                // Validaciones propias del repositorio (cursos vacíos o duplicados).
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al registrar al estudiante {Email}.", estudiante.Email);
                ModelState.AddModelError(string.Empty,
                    "Ocurrió un error al registrar al estudiante. No se guardó ningún dato.");
            }

            await LoadCoursesAsync(model);
            return View(model);
        }

        // Carga los cursos disponibles para pintar los checkboxes.
        private async Task LoadCoursesAsync(StudentViewModel model)
        {
            var courses = await _courseRepository.GetCourses();
            model.AvailableCourses = courses.OrderBy(c => c.Id).ToList();
        }

        // Indica si la excepción de EF Core proviene de alguno de los errores de SQL Server indicados.
        private static bool IsSqlError(DbUpdateException ex, params int[] numbers)
        {
            return ex.InnerException is SqlException sqlEx && numbers.Contains(sqlEx.Number);
        }
    }
}
