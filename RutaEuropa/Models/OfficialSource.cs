using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Fuente oficial de donde se obtiene un dato (precio, requisito...).
    public class OfficialSource
    {
        [Key]
        public int OfficialSourceId { get; set; }

        [Required(ErrorMessage = "El nombre de la fuente es obligatorio.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
        [Display(Name = "Nombre de la fuente")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "La URL es obligatoria.")]
        [Url(ErrorMessage = "La URL no es válida (debe empezar con http:// o https://).")]
        [StringLength(300, ErrorMessage = "La URL no puede superar 300 caracteres.")]
        [Display(Name = "URL")]
        public string Url { get; set; } = string.Empty;

        public ICollection<Course>? Courses { get; set; }
        public ICollection<CostItem>? CostItems { get; set; }
        public ICollection<Requirement>? Requirements { get; set; }
    }
}
