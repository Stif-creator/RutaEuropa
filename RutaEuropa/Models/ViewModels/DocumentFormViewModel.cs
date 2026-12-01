using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Models.ViewModels
{
    // Formulario de un documento. NO tiene UserId (sale del claim) ni UpdatedAt (lo pone el servidor).
    public class DocumentFormViewModel
    {
        public int UserDocumentId { get; set; }

        [Required(ErrorMessage = "El nombre del documento es obligatorio.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 150 caracteres.")]
        [Display(Name = "Documento")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Estado")]
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

        [StringLength(500, ErrorMessage = "Las notas no pueden superar 500 caracteres.")]
        [Display(Name = "Notas")]
        public string? Notes { get; set; }

        [Display(Name = "Requisito relacionado")]
        public int? RequirementId { get; set; }

        [ValidateNever] public SelectList? Requirements { get; set; }
    }
}
