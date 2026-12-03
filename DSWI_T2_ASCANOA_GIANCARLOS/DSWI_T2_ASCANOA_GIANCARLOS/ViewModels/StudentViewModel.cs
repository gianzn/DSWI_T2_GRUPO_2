using System.ComponentModel.DataAnnotations;
using DSW1_T2_Grupo2.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DSW1_T2_Grupo2.ViewModels
{
    // Datos que viajan entre el formulario Create.cshtml y StudentController.
    public class StudentViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        [Display(Name = "Nombre")]
        public string Name { get; set; } = string.Empty;

        // Nullable para que [Required] detecte el campo vacío
        // (un DateOnly normal tomaría 01/01/0001 por defecto).
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Fecha de nacimiento")]
        public DateOnly? DateOfBirth { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        // IDs de los checkboxes marcados en el formulario.
        [Display(Name = "Cursos")]
        public List<int> SelectedCourseIds { get; set; } = new();

        // Cursos para pintar los checkboxes. No llega desde el formulario,
        // el controlador la vuelve a cargar, por eso no se valida.
        [ValidateNever]
        public List<Course> AvailableCourses { get; set; } = new();

        // Validaciones que dependen de la lógica y no de un solo atributo.
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (DateOfBirth.HasValue)
            {
                if (DateOfBirth.Value > today)
                {
                    yield return new ValidationResult(
                        "La fecha de nacimiento no puede ser futura.",
                        new[] { nameof(DateOfBirth) });
                }
                else if (DateOfBirth.Value < today.AddYears(-100))
                {
                    yield return new ValidationResult(
                        "Ingrese una fecha de nacimiento válida.",
                        new[] { nameof(DateOfBirth) });
                }
            }

            if (SelectedCourseIds == null || SelectedCourseIds.Count == 0)
            {
                yield return new ValidationResult(
                    "Debe seleccionar al menos un curso.",
                    new[] { nameof(SelectedCourseIds) });
            }
            else if (SelectedCourseIds.Distinct().Count() != SelectedCourseIds.Count)
            {
                yield return new ValidationResult(
                    "No se permiten cursos duplicados.",
                    new[] { nameof(SelectedCourseIds) });
            }
        }
    }
}
