using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RutaEuropa.Models
{
    // Perfil del estudiante. Relación 1–1 con User usando PK compartida
    // (igual que Warranty/Product en clase): UserId es a la vez PK y FK.
    public class StudentProfile
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UserId { get; set; }
        public User? User { get; set; }

        // Prefijo del país (p. ej. "+591"). Se elige de una lista con banderas.
        [StringLength(5)]
        [Display(Name = "Prefijo")]
        public string? PhonePrefix { get; set; }

        // Número sin el prefijo (solo dígitos y espacios).
        [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
        [RegularExpression(@"^[0-9 ]{6,20}$", ErrorMessage = "El número solo puede tener dígitos y espacios (mínimo 6).")]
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
        // Primer día de clases en Irlanda (antes se llamaba "fecha deseada de inicio").
        [Display(Name = "Fecha en que quieres empezar tu curso")]
        public DateTime? DesiredStartDate { get; set; }

        [Range(1, 52, ErrorMessage = "Las semanas de curso deben estar entre 1 y 52.")]
        [Display(Name = "Semanas de curso")]
        public int? CourseWeeks { get; set; }

        // FK opcional hacia Course (N–1)
        [Display(Name = "Curso preferido")]
        public int? PreferredCourseId { get; set; }
        public Course? PreferredCourse { get; set; }

        [Display(Name = "¿Tuvo un rechazo de visa previo?")]
        public bool HasPreviousVisaRefusal { get; set; }

        [Display(Name = "¿Planea trabajar en Irlanda?")]
        public bool PlansToWork { get; set; }

        [StringLength(500, ErrorMessage = "Las notas no pueden superar 500 caracteres.")]
        [Display(Name = "Notas")]
        public string? Notes { get; set; }
    }
}
