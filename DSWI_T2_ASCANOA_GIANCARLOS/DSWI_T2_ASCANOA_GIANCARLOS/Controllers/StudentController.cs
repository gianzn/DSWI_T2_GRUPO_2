using DSW1_T2_Grupo2.Interfaces;
using DSW1_T2_Grupo2.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DSW1_T2_Grupo2.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;

        // Los repositorios llegan por inyección de dependencias (registrados en Program.cs).
        public StudentController(
            IStudentRepository studentRepository,
            ICourseRepository courseRepository)
        {
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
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

        // Carga los cursos disponibles para pintar los checkboxes.
        private async Task LoadCoursesAsync(StudentViewModel model)
        {
            var courses = await _courseRepository.GetCourses();
            model.AvailableCourses = courses.OrderBy(c => c.Id).ToList();
        }
    }
}
