using DSW1_T2_Grupo2.Models;
using DSW1_T2_Grupo2.Models;

namespace DSW1_T2_Grupo2.Interfaces
{
    public interface IStudentRepository
    {
        Task RegistrarEstudiante(
            Student estudiante,
            List<int> cursosIds);
    }
}

