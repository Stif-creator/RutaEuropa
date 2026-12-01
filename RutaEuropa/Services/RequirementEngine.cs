using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Services
{
    // Decide QUÉ requisitos le corresponden a un estudiante según su perfil.
    // Regla por condición:
    //   Always                → siempre aplica
    //   OnlyMinors            → solo si es menor de 18 (edad calculada con BirthDate)
    //   OnlyIfPreviousRefusal → solo si marcó "Tuve un rechazo de visa previo"
    //   OnlyIfPlansToWork     → solo si marcó "Planeo trabajar en Irlanda"
    // Solo se consideran requisitos ACTIVOS, ordenados por etapa y orden.
    public static class RequirementEngine
    {
        public const int AdultAge = 18;

        // Edad cumplida a la fecha "today". null si no hay fecha de nacimiento.
        public static int? CalculateAge(DateTime? birthDate, DateTime today)
        {
            if (!birthDate.HasValue) return null;
            int age = today.Year - birthDate.Value.Year;
            if (birthDate.Value.Date > today.AddYears(-age)) age--; // aún no cumplió años este año
            return age;
        }

        public static bool Applies(Requirement requirement, StudentProfile? profile, DateTime today)
        {
            if (!requirement.IsActive) return false;

            switch (requirement.Condition)
            {
                case RequirementCondition.Always:
                    return true;
                case RequirementCondition.OnlyMinors:
                    int? age = CalculateAge(profile?.BirthDate, today);
                    return age.HasValue && age.Value < AdultAge; // sin fecha de nacimiento no sabemos: no se muestra
                case RequirementCondition.OnlyIfPreviousRefusal:
                    return profile?.HasPreviousVisaRefusal == true;
                case RequirementCondition.OnlyIfPlansToWork:
                    return profile?.PlansToWork == true;
                default:
                    return false;
            }
        }

        public static List<Requirement> GetApplicable(IEnumerable<Requirement> requirements, StudentProfile? profile, DateTime today)
        {
            return requirements
                .Where(r => Applies(r, profile, today))
                .OrderBy(r => r.Stage)
                .ThenBy(r => r.SortOrder)
                .ToList();
        }

        // Explicación corta para el estudiante: por qué le aparece un requisito condicional.
        public static string? Reason(RequirementCondition condition) => condition switch
        {
            RequirementCondition.OnlyMinors => "Aplica porque eres menor de edad",
            RequirementCondition.OnlyIfPreviousRefusal => "Aplica porque tuviste un rechazo de visa",
            RequirementCondition.OnlyIfPlansToWork => "Aplica porque planeas trabajar",
            _ => null
        };
    }

    // Foto del checklist de un usuario: su perfil, los requisitos que le aplican y el estado de cada documento.
    // La usan el Checklist y el Dashboard, así el % se calcula igual en todos lados.
    // "Completado" = documento APROBADO por el asesor (ya no basta con marcar una casilla).
    public class ChecklistSnapshot
    {
        public StudentProfile? Profile { get; set; }
        public List<Requirement> Applicable { get; set; } = new();
        public HashSet<int> CompletedIds { get; set; } = new();

        // Progreso por requisito (archivo subido, estado, mensaje del asesor). Clave = RequirementId.
        public Dictionary<int, UserRequirementProgress> Progress { get; set; } = new();

        public UserRequirementProgress? ProgressOf(int requirementId) =>
            Progress.TryGetValue(requirementId, out var p) ? p : null;

        public ReviewStatus StatusOf(int requirementId) => ProgressOf(requirementId)?.Status ?? ReviewStatus.NotSubmitted;

        // Cuántos requisitos aplicables están en cierto estado (p. ej. cuántos esperan revisión).
        public int CountByStatus(ReviewStatus status) => Applicable.Count(r => StatusOf(r.RequirementId) == status);

        public int CompletedCount(RequirementStage? stage = null) =>
            Applicable.Count(r => (stage == null || r.Stage == stage) && CompletedIds.Contains(r.RequirementId));

        public int TotalCount(RequirementStage? stage = null) =>
            Applicable.Count(r => stage == null || r.Stage == stage);

        public int Percent(RequirementStage? stage = null)
        {
            int total = TotalCount(stage);
            return total == 0 ? 0 : CompletedCount(stage) * 100 / total;
        }

        public static async Task<ChecklistSnapshot> LoadAsync(AppDbContext context, int userId)
        {
            var profile = await context.StudentProfiles.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == userId);

            var active = await context.Requirements
                .AsNoTracking()
                .Include(r => r.OfficialSource)
                .Where(r => r.IsActive)
                .ToListAsync();

            var progress = await context.UserRequirementProgress
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .ToListAsync();

            return new ChecklistSnapshot
            {
                Profile = profile,
                Applicable = RequirementEngine.GetApplicable(active, profile, DateTime.Today),
                CompletedIds = progress.Where(p => p.Status == ReviewStatus.Approved).Select(p => p.RequirementId).ToHashSet(),
                Progress = progress.ToDictionary(p => p.RequirementId)
            };
        }
    }
}
