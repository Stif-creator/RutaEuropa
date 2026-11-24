using System.ComponentModel.DataAnnotations;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Models
{
    // Concepto de costo del viaje. CostType indica si es un PAGO o FONDOS A DEMOSTRAR.
    public class CostItem
    {
        [Key]
        public int CostItemId { get; set; }

        [Required(ErrorMessage = "El nombre del costo es obligatorio.")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 120 caracteres.")]
        [Display(Name = "Concepto")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "La descripción no puede superar 1000 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0", "1000000", ErrorMessage = "El monto debe ser mayor o igual a 0.")]
        [Display(Name = "Monto (EUR)")]
        public decimal AmountEur { get; set; }

        [Display(Name = "Tipo")]
        public CostType CostType { get; set; } = CostType.Payment;

        [Display(Name = "¿Se cobra por semana?")]
        public bool IsPerWeek { get; set; }

        [Display(Name = "¿Obligatorio?")]
        public bool IsMandatory { get; set; }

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
