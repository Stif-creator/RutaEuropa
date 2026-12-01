namespace RutaEuropa.Models.ViewModels
{
    // Una fila del reporte "Mis presupuestos" (resultado del group by de LINQ).
    public class BudgetSummaryViewModel
    {
        public int BudgetEstimateId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public int Weeks { get; set; }
        public int LineCount { get; set; }
        public decimal TotalPaymentsEur { get; set; }
        public decimal TotalFundsEur { get; set; }
    }
}
