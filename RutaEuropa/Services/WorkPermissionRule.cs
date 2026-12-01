using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;

namespace RutaEuropa.Services
{
    // Regla "semanas mínimas de curso para poder trabajar".
    // El valor NO está escrito en el código como dato oficial: se guarda en AppSettings
    // y el Admin lo edita en /Admin/Settings indicando que debe verificarse en la fuente oficial.
    public static class WorkPermissionRule
    {
        public const string Key = "MinWeeksForWorkPermission";

        // Valor de EJEMPLO – SIN VERIFICAR (solo se usa si el Admin aún no lo configuró).
        public const int DefaultMinWeeks = 25;

        public const string OfficialSourceUrl = "https://www.irishimmigration.ie";

        public static async Task<int> GetMinWeeksAsync(AppDbContext context)
        {
            var value = await context.AppSettings.AsNoTracking()
                .Where(s => s.Key == Key)
                .Select(s => s.Value)
                .FirstOrDefaultAsync();

            return int.TryParse(value, out int weeks) && weeks > 0 ? weeks : DefaultMinWeeks;
        }

        // true si el estudiante quiere trabajar pero eligió menos semanas que el mínimo.
        public static bool IsBelowMinimum(bool plansToWork, int? weeks, int minWeeks)
            => plansToWork && weeks.HasValue && weeks.Value < minWeeks;

        public static string WarningText(int weeks, int minWeeks) =>
            $"Elegiste {weeks} semanas y marcaste que planeas trabajar. Con menos de {minWeeks} semanas " +
            "de curso es posible que NO obtengas permiso para trabajar en Irlanda. " +
            "Este mínimo es orientativo: verifícalo en la fuente oficial o consulta a un asesor.";
    }
}
