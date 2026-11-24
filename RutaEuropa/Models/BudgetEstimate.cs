using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Presupuesto guardado por el usuario. Los totales de PAGOS y de FONDOS
    // se guardan por separado: nunca existe un "total general".
    public class BudgetEstimate
    {
        [Key]
        public int BudgetEstimateId { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        [Display(Name = "Curso")]
        public int? CourseId { get; set; }
        public Course? Course { get; set; }

        [Range(1, 52, ErrorMessage = "Las semanas deben estar entre 1 y 52.")]
        [Display(Name = "Semanas")]
        public int Weeks { get; set; }

        [Display(Name = "Total a pagar (EUR)")]
        public decimal TotalPaymentsEur { get; set; }

        [Display(Name = "Fondos a demostrar (EUR)")]
        public decimal TotalFundsEur { get; set; }

        [Display(Name = "Creado el")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<BudgetEstimateLine>? Lines { get; set; }
    }
}
