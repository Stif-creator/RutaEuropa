namespace RutaEuropa.Models.ViewModels
{
    // Datos que muestra el dashboard del estudiante (todos reales desde el Sprint 5).
    public class DashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string FirstName => FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? FullName;

        public int ProfilePercent { get; set; }

        // Checklist (requisitos que le aplican según su perfil)
        public int ChecklistPercent { get; set; }
        public int ChecklistCompleted { get; set; }
        public int ChecklistTotal { get; set; }

        // Documentos de los requisitos (se suben en "Plan de viaje y documentos")
        public int DocumentsToUpload { get; set; }   // falta subir
        public int DocumentsInReview { get; set; }   // esperando al asesor
        public int DocumentsRejected { get; set; }   // hay que corregir y volver a subir

        // Solicitudes al asesor
        public int AdvisorRequestsTotal { get; set; }
        public int AdvisorRequestsWaiting { get; set; }

        // Último presupuesto guardado (null si todavía no hay ninguno).
        public decimal? LastBudgetPaymentsEur { get; set; }
        public decimal? LastBudgetFundsEur { get; set; }
        public DateTime? LastBudgetDate { get; set; }
        public string? LastBudgetCourse { get; set; }
        public int? LastBudgetId { get; set; }

        // "Tu progreso": 4 pasos principales del proceso.
        public List<(string Text, bool Done)> Steps => new()
        {
            ("Crear tu cuenta", true),
            ("Completar tu perfil", ProfilePercent == 100),
            ("Guardar tu presupuesto", LastBudgetDate.HasValue),
            ("Completar tu plan de viaje", ChecklistTotal > 0 && ChecklistCompleted == ChecklistTotal)
        };
        public int StepsDone => Steps.Count(s => s.Done);
        public int StepsPercent => StepsDone * 100 / Steps.Count;
    }
}
