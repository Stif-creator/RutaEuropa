using System.ComponentModel.DataAnnotations;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Models
{
    // Requisito o trámite que debe cumplir el estudiante (antes del viaje o al llegar).
    public class Requirement
    {
        [Key]
        public int RequirementId { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 150 caracteres.")]
        [Display(Name = "Requisito")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1500, ErrorMessage = "La descripción no puede superar 1500 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Description { get; set; }

        [Display(Name = "Etapa")]
        public RequirementStage Stage { get; set; } = RequirementStage.PreTravel;

        [Range(0, 1000, ErrorMessage = "El orden debe estar entre 0 y 1000.")]
        [Display(Name = "Orden")]
        public int SortOrder { get; set; }

        [Display(Name = "¿Obligatorio?")]
        public bool IsMandatory { get; set; } = true;

        [Display(Name = "Condición")]
        public RequirementCondition Condition { get; set; } = RequirementCondition.Always;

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
