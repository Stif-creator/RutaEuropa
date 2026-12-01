using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace RutaEuropa.Services
{
    // Reglas comunes para los datos "verificables" (cursos, costos y requisitos).
    // Las usan los tres controladores del Admin, por eso están en un solo lugar.
    public static class VerificationRules
    {
        // fieldPrefix = nombre del objeto dentro del formulario (p. ej. "Course"),
        // para que el error aparezca debajo del campo correcto.
        public static void Validate(ModelStateDictionary modelState, string fieldPrefix, DateTime? lastVerifiedDate, int? officialSourceId)
        {
            if (lastVerifiedDate.HasValue && lastVerifiedDate.Value.Date > DateTime.Today)
            {
                modelState.AddModelError($"{fieldPrefix}.LastVerifiedDate", "La fecha de verificación no puede ser futura.");
            }

            // "✔ Verificado" siempre debe decir DÓNDE se verificó.
            if (lastVerifiedDate.HasValue && !officialSourceId.HasValue)
            {
                modelState.AddModelError($"{fieldPrefix}.OfficialSourceId", "Si indicas una fecha de verificación, elige también la fuente oficial.");
            }
        }
    }
}
