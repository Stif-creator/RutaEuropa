using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using RutaEuropa.Services;

namespace RutaEuropa.Models.ViewModels
{
    // Formulario del perfil. NO tiene UserId: el usuario se toma del claim de la cookie,
    // así nadie puede editar el perfil de otro mandando un id distinto (sobre-posting).
    // IValidatableObject permite validaciones que dependen de la fecha de hoy.
    public class ProfileViewModel : IValidatableObject
    {
        public const int MinimumAge = 18;

        [Display(Name = "Prefijo")]
        public string? PhonePrefix { get; set; } = PhoneCountries.DefaultPrefix;

        [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
        [RegularExpression(@"^[0-9 ]{6,20}$", ErrorMessage = "El número solo puede tener dígitos y espacios (mínimo 6), sin el prefijo.")]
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
        [Display(Name = "Fecha en que quieres empezar tu curso")]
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

        // Semanas mínimas para trabajar (configurable por el Admin). Solo para mostrar el aviso.
        [ValidateNever]
        public int MinWeeksForWork { get; set; } = WorkPermissionRule.DefaultMinWeeks;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            DateTime today = DateTime.Today;

            // Si escribe un número, el prefijo debe ser uno de la lista.
            if (!string.IsNullOrWhiteSpace(Phone) && !PhoneCountries.IsValid(PhonePrefix))
                yield return new ValidationResult("Elige el prefijo de tu país.", new[] { nameof(PhonePrefix) });

            if (BirthDate.HasValue)
            {
                if (BirthDate.Value > today)
                    yield return new ValidationResult("La fecha de nacimiento no puede ser futura.", new[] { nameof(BirthDate) });
                else if (BirthDate.Value < today.AddYears(-100))
                    yield return new ValidationResult("La fecha de nacimiento no es razonable (más de 100 años).", new[] { nameof(BirthDate) });
                else if (BirthDate.Value > today.AddYears(-MinimumAge))
                    yield return new ValidationResult("Debes ser mayor de 18 años para usar Ruta Europa.", new[] { nameof(BirthDate) });
            }

            if (DesiredStartDate.HasValue)
            {
                if (DesiredStartDate.Value < today)
                    yield return new ValidationResult("La fecha de inicio del curso no puede estar en el pasado.", new[] { nameof(DesiredStartDate) });
                else if (DesiredStartDate.Value > today.AddYears(5))
                    yield return new ValidationResult("La fecha de inicio del curso no puede ser dentro de más de 5 años.", new[] { nameof(DesiredStartDate) });
            }
        }
    }
}
