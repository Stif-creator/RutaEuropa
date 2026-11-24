using System.ComponentModel.DataAnnotations;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Models
{
    // Línea de un presupuesto guardado. Es una "foto": copia el concepto y el monto
    // del momento del cálculo, así no cambia si después cambian los precios.
    public class BudgetEstimateLine
    {
        [Key]
        public int BudgetEstimateLineId { get; set; }

        public int BudgetEstimateId { get; set; }
        public BudgetEstimate? BudgetEstimate { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Concepto")]
        public string Concept { get; set; } = string.Empty;

        [Display(Name = "Monto (EUR)")]
        public decimal AmountEur { get; set; }

        [Display(Name = "Tipo")]
        public CostType CostType { get; set; }
    }
}
