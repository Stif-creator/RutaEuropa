using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;

namespace RutaEuropa.Services
{
    // Una línea del resultado: concepto, monto y de dónde sale el dato.
    public class BudgetLine
    {
        public string Concept { get; set; } = string.Empty;
        public decimal AmountEur { get; set; }
        public CostType CostType { get; set; }

        // Datos para la insignia "Verificado / Sin verificar".
        // HasVerificationInfo = false en servicios de la agencia (son precios propios, no oficiales).
        public bool HasVerificationInfo { get; set; } = true;
        public DateTime? LastVerifiedDate { get; set; }
        public string? SourceName { get; set; }
        public string? SourceUrl { get; set; }

        // Convierte la línea en los datos que necesita la insignia de verificación.
        public VerificationBadgeViewModel ToBadge() => new()
        {
            HasVerificationInfo = HasVerificationInfo,
            LastVerifiedDate = LastVerifiedDate,
            SourceName = SourceName,
            SourceUrl = SourceUrl
        };
    }

    // Resultado del cálculo: dos listas y dos totales SEPARADOS.
    // A propósito NO existe una propiedad "TotalGeneral": pagos y fondos nunca se suman.
    public class BudgetResult
    {
        public List<BudgetLine> PaymentLines { get; } = new();
        public List<BudgetLine> FundLines { get; } = new();

        public decimal TotalPaymentsEur => PaymentLines.Sum(l => l.AmountEur);
        public decimal TotalFundsEur => FundLines.Sum(l => l.AmountEur);
    }

    // Lógica de la calculadora. No usa la base de datos: recibe los datos ya cargados
    // y solo hace cuentas. Así es fácil de leer y de probar.
    public static class BudgetCalculator
    {
        public static BudgetResult Calculate(
            Course course,
            int weeks,
            IEnumerable<AgencyService> services,
            IEnumerable<CostItem> costItems)
        {
            var result = new BudgetResult();

            // 1) El curso: precio por semana × semanas. Siempre es un PAGO.
            result.PaymentLines.Add(new BudgetLine
            {
                Concept = $"Curso: {course.Name} – {course.SchoolName} ({weeks} sem × € {course.WeeklyPriceEur:N2})",
                AmountEur = course.WeeklyPriceEur * weeks,
                CostType = CostType.Payment,
                LastVerifiedDate = course.LastVerifiedDate,
                SourceName = course.OfficialSource?.Name,
                SourceUrl = course.OfficialSource?.Url
            });

            // 2) Servicios de la agencia elegidos: precio fijo. Son PAGOS.
            foreach (var service in services)
            {
                result.PaymentLines.Add(new BudgetLine
                {
                    Concept = $"Servicio de la agencia: {service.Name}",
                    AmountEur = service.PriceEur,
                    CostType = CostType.Payment,
                    HasVerificationInfo = false
                });
            }

            // 3) Costos: si IsPerWeek, se multiplica por las semanas.
            //    Según su CostType van al bloque de Pagos o al de Fondos.
            foreach (var item in costItems)
            {
                var line = new BudgetLine
                {
                    Concept = item.IsPerWeek
                        ? $"{item.Name} ({weeks} sem × € {item.AmountEur:N2})"
                        : item.Name,
                    AmountEur = item.IsPerWeek ? item.AmountEur * weeks : item.AmountEur,
                    CostType = item.CostType,
                    LastVerifiedDate = item.LastVerifiedDate,
                    SourceName = item.OfficialSource?.Name,
                    SourceUrl = item.OfficialSource?.Url
                };

                if (item.CostType == CostType.ProofOfFunds)
                    result.FundLines.Add(line);
                else
                    result.PaymentLines.Add(line);
            }

            return result;
        }
    }
}
