namespace RutaEuropa.Services
{
    // Lista de países para el prefijo telefónico del perfil.
    // La bandera se dibuja con un SVG propio (_Flag.cshtml) porque Windows no muestra
    // los emojis de banderas (aparecen como letras "BO", "IE"...).
    public static class PhoneCountries
    {
        public record Country(string Iso, string Name, string Prefix);

        public const string DefaultPrefix = "+591"; // Bolivia

        public static readonly IReadOnlyList<Country> All = new List<Country>
        {
            new("BO", "Bolivia", "+591"),
            new("IE", "Irlanda", "+353"),
            new("AR", "Argentina", "+54"),
            new("BR", "Brasil", "+55"),
            new("CL", "Chile", "+56"),
            new("CO", "Colombia", "+57"),
            new("EC", "Ecuador", "+593"),
            new("ES", "España", "+34"),
            new("US", "Estados Unidos", "+1"),
            new("PY", "Paraguay", "+595"),
            new("PE", "Perú", "+51"),
            new("GB", "Reino Unido", "+44")
        };

        public static bool IsValid(string? prefix) => All.Any(c => c.Prefix == prefix);

        public static Country? Find(string? prefix) => All.FirstOrDefault(c => c.Prefix == prefix);

        // Para teléfonos guardados antes de este cambio ("+591 70000002"):
        // separa el prefijo conocido del número. Devuelve (prefijo, número).
        public static (string? Prefix, string? Number) Split(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return (null, phone);
            string p = phone.Trim();
            if (!p.StartsWith('+')) return (null, p);

            // Se prueba primero el prefijo más largo (+591 antes que +5...).
            foreach (var c in All.OrderByDescending(c => c.Prefix.Length))
            {
                if (p.StartsWith(c.Prefix))
                    return (c.Prefix, p.Substring(c.Prefix.Length).Trim());
            }
            return (null, p.TrimStart('+').Trim());
        }
    }
}
