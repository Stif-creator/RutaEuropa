using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RutaEuropa.Models.ViewModels
{
    // Formulario del perfil. NO tiene UserId: el usuario se toma del claim de la cookie,
    // así nadie puede editar el perfil de otro mandando un id distinto (sobre-posting).
    // IValidatableObject permite validaciones que dependen de la fecha de hoy.
    public class ProfileViewModel : IValidatableObject
    {
        [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
        [RegularExpression(@"^\+?[0-9 ]{7,20}$", ErrorMessage = "El teléfono solo puede tener números, espacios y un + inicial (mínimo 7 dígitos).")]
        [Display(Name = "Teléfono")]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? BirthDate { get; set; }

        [StringLength(80, ErrorMessage = "La ciudad no puede superar 80 caracteres.")]
        [Display(Name = "Ciudad de residencia")]
        public string? CityOfResidence { get; set; }

        [StringLength(80, ErrorMessage = "La ocupación no puede superar 80 caracteres.")]
        [Display(Name = "Ocupación")]
        public string? Occupation { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha deseada de inicio")]
        public DateTime? DesiredStartDate { get; set; }

        [Range(1, 52, ErrorMessage = "Las semanas de curso deben estar entre 1 y 52.")]
        [Display(Name = "Semanas de curso")]
        public int? CourseWeeks { get; set; }

        [Display(Name = "Curso preferido")]
        public int? PreferredCourseId { get; set; }

        [Display(Name = "Tuve un rechazo de visa previo")]
        public bool HasPreviousVisaRefusal { get; set; }

        [Display(Name = "Planeo trabajar en Irlanda")]
        public bool PlansToWork { get; set; }

        [StringLength(500, ErrorMessage = "Las notas no pueden superar 500 caracteres.")]
        [Display(Name = "Notas")]
        public string? Notes { get; set; }

        // Combo de cursos (como ProductWarranty en clase). No se valida: lo llena el controlador.
        [ValidateNever]
        public SelectList? Courses { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            DateTime today = DateTime.Today;

            if (BirthDate.HasValue)
            {
                if (BirthDate.Value > today)
                    yield return new ValidationResult("La fecha de nacimiento no puede ser futura.", new[] { nameof(BirthDate) });
                else if (BirthDate.Value < today.AddYears(-100))
                    yield return new ValidationResult("La fecha de nacimiento no es razonable (más de 100 años).", new[] { nameof(BirthDate) });
                else if (BirthDate.Value > today.AddYears(-10))
                    yield return new ValidationResult("Debes tener al menos 10 años.", new[] { nameof(BirthDate) });
            }

            if (DesiredStartDate.HasValue && DesiredStartDate.Value > today.AddYears(5))
                yield return new ValidationResult("La fecha deseada de inicio no puede ser dentro de más de 5 años.", new[] { nameof(DesiredStartDate) });
        }
    }
}
