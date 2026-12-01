namespace RutaEuropa.Models.ViewModels
{
    // Datos para la insignia "⚠ Sin verificar" / "✔ Verificado el … · Fuente: X".
    // Se usa en la calculadora y en los listados del Admin (partial _VerificationBadge).
    public class VerificationBadgeViewModel
    {
        public DateTime? LastVerifiedDate { get; set; }
        public string? SourceName { get; set; }
        public string? SourceUrl { get; set; }

        // false = es un precio propio de la agencia (no se verifica con una fuente oficial).
        public bool HasVerificationInfo { get; set; } = true;

        public static VerificationBadgeViewModel From(DateTime? date, OfficialSource? source) =>
            new() { LastVerifiedDate = date, SourceName = source?.Name, SourceUrl = source?.Url };
    }
}
