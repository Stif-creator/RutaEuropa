using System.ComponentModel.DataAnnotations;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Models
{
    // Documento que el estudiante va preparando (solo información, no se sube el archivo).
    public class UserDocument
    {
        [Key]
        public int UserDocumentId { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        [Display(Name = "Requisito relacionado")]
        public int? RequirementId { get; set; }
        public Requirement? Requirement { get; set; }

        [Required(ErrorMessage = "El nombre del documento es obligatorio.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
        [Display(Name = "Documento")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Estado")]
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

        [StringLength(500, ErrorMessage = "Las notas no pueden superar 500 caracteres.")]
        [Display(Name = "Notas")]
        public string? Notes { get; set; }

        [Display(Name = "Actualizado el")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
