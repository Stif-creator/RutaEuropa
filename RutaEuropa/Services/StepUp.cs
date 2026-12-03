using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace RutaEuropa.Services
{
    // "Modo verificado" de 30 minutos para el Admin y el Asesor.
    // Cuando el usuario pone la huella, guardamos en su cookie de sesión un claim con la hora
    // ("stepup_at"). Durante los 30 minutos siguientes puede hacer cambios críticos sin volver a
    // ponerla. Pasado ese tiempo, el filtro [RequireRecentVerification] le pide la huella otra vez.
    public static class StepUp
    {
        public const string ClaimType = "stepup_at";
        public const string MethodClaimType = "stepup_method";   // "biometric" o "password"
        public static readonly TimeSpan Window = TimeSpan.FromMinutes(30);

        // ¿Le quedan minutos de verificación? remaining = cuánto le queda.
        public static bool IsFresh(ClaimsPrincipal user, out TimeSpan remaining)
        {
            remaining = TimeSpan.Zero;
            var value = user.FindFirstValue(ClaimType);
            if (!long.TryParse(value, out long unix)) return false;

            var verifiedAt = DateTimeOffset.FromUnixTimeSeconds(unix);
            remaining = verifiedAt + Window - DateTimeOffset.UtcNow;
            return remaining > TimeSpan.Zero;
        }

        // Vuelve a emitir la cookie con la hora de verificación actualizada (método: "biometric" o "password").
        public static async Task MarkVerifiedAsync(HttpContext http, string method)
        {
            var current = await http.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (current.Principal == null) return;

            var claims = current.Principal.Claims
                .Where(c => c.Type != ClaimType && c.Type != MethodClaimType)
                .ToList();
            claims.Add(new Claim(ClaimType, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()));
            claims.Add(new Claim(MethodClaimType, method));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity), current.Properties);
            http.User = new ClaimsPrincipal(identity);
        }

        // Solo el Admin y el Asesor necesitan la verificación para sus cambios críticos.
        public static bool AppliesTo(ClaimsPrincipal user) =>
            user.IsInRole(RutaEuropa.Data.DbSeeder.RoleAdmin) || user.IsInRole(RutaEuropa.Data.DbSeeder.RoleAdvisor);
    }
}
