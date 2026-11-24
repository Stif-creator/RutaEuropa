namespace RutaEuropa.Models.ViewModels
{
    // Datos que muestra el dashboard. Por ahora los porcentajes son 0
    // (placeholder); se conectan con datos reales en los Sprints 3 y 5.
    public class DashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public int ProfilePercent { get; set; }
        public int ChecklistPercent { get; set; }

        // Último presupuesto guardado (null si todavía no hay ninguno).
        public decimal? LastBudgetPaymentsEur { get; set; }
        public decimal? LastBudgetFundsEur { get; set; }
        public DateTime? LastBudgetDate { get; set; }
    }
}
