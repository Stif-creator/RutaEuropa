using System.Security.Claims;
using RutaEuropa.Data;
using RutaEuropa.Models;

namespace RutaEuropa.Services
{
    // Escribe en la auditoría. Dos formas de usarlo:
    //   Add(...)       → agrega el registro y se guarda junto con el cambio (mismo SaveChangesAsync).
    //   LogAsync(...)  → agrega y guarda en ese momento (para acciones que no guardan nada más, p. ej. un login fallido).
    // Nunca se guardan contraseñas ni el texto de los mensajes del chat: solo QUÉ pasó.
    public static class Auditor
    {
        public const string Access = "Acceso";
        public const string Documents = "Documentos";
        public const string Chat = "Chat";
        public const string Catalog = "Catálogo";
        public const string Users = "Usuarios";
        public const string Settings = "Configuración";
        public const string Profile = "Perfil";
        public const string Budgets = "Presupuestos";
        public const string Requests = "Solicitudes";

        public static readonly string[] Categories = { Access, Documents, Chat, Catalog, Users, Settings, Profile, Budgets, Requests };

        // Con el usuario logueado (se leen sus claims).
        public static void Add(AppDbContext context, ClaimsPrincipal user, string category, string action)
        {
            int? userId = int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : null;
            string role = user.FindFirstValue(ClaimTypes.Role) ?? "—";
            Add(context, userId, user.Identity?.Name ?? "(anónimo)", role, category, action);
        }

        // Con datos explícitos (login, registro: todavía no hay cookie).
        public static void Add(AppDbContext context, int? userId, string userName, string role, string category, string action)
        {
            context.AuditLogs.Add(new AuditLog
            {
                CreatedAt = DateTime.Now,
                UserId = userId,
                UserName = Cut(userName, 150),
                Role = Cut(role, 20),
                Category = category,
                Action = Cut(action, 500)
            });
        }

        public static async Task LogAsync(AppDbContext context, ClaimsPrincipal user, string category, string action)
        {
            Add(context, user, category, action);
            await context.SaveChangesAsync();
        }

        public static async Task LogAsync(AppDbContext context, int? userId, string userName, string role, string category, string action)
        {
            Add(context, userId, userName, role, category, action);
            await context.SaveChangesAsync();
        }

        private static string Cut(string text, int max) => text.Length <= max ? text : text[..max];
    }
}
