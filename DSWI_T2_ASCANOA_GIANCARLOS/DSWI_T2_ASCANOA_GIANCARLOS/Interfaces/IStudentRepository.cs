using DSW1_T2_Grupo2.Models;

namespace DSW1_T2_Grupo2.Interfaces
{
    public interface IStudentRepository
    {
        Task RegistrarEstudiante(
            Student estudiante,
            List<int> cursosIds);

        // Opcional, para la vista de listado (Student/Index).
        Task<List<Student>> GetStudents();
    }
}
