using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Curso de inglés ofrecido por una escuela en Irlanda.
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 120 caracteres.")]
        [Display(Name = "Curso")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre de la escuela es obligatorio.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "La escuela debe tener entre 2 y 120 caracteres.")]
        [Display(Name = "Escuela")]
        public string SchoolName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "La ciudad debe tener entre 2 y 80 caracteres.")]
        [Display(Name = "Ciudad")]
        public string City { get; set; } = string.Empty;

        [Range(1, 40, ErrorMessage = "Las horas semanales deben estar entre 1 y 40.")]
        [Display(Name = "Horas por semana")]
        public int WeeklyHours { get; set; }

        [Range(typeof(decimal), "0", "100000", ErrorMessage = "El precio debe ser un monto mayor o igual a 0.")]
        [Display(Name = "Precio por semana (EUR)")]
        public decimal WeeklyPriceEur { get; set; }

        [StringLength(1000, ErrorMessage = "La descripción no puede superar 1000 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Description { get; set; }

        [Display(Name = "Activo")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Fuente oficial")]
        public int? OfficialSourceId { get; set; }
        public OfficialSource? OfficialSource { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de verificación")]
        public DateTime? LastVerifiedDate { get; set; }
    }
}
