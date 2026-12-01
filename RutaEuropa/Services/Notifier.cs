using RutaEuropa.Data;
using RutaEuropa.Models;

namespace RutaEuropa.Services
{
    // Crea avisos para la campanita. NO guarda por sí solo: el aviso se guarda junto con el
    // cambio que lo produjo (en el mismo SaveChangesAsync del controlador), así nunca queda
    // un aviso de algo que finalmente no se guardó.
    public static class Notifier
    {
        public const string KindApproved = "check";
        public const string KindRejected = "x";
        public const string KindMessage = "message";
        public const string KindWarning = "warning";

        public static void Add(AppDbContext context, int userId, string message, string? url, string kind)
        {
            context.Notifications.Add(new Notification
            {
                UserId = userId,
                Message = message.Length <= 300 ? message : message[..297] + "...",
                Url = url,
                Kind = kind,
                CreatedAt = DateTime.Now,
                IsRead = false
            });
        }

        // Avisa a TODOS los asesores activos (los mensajes y documentos de los estudiantes van al equipo de asesores).
        public static void AddForAdvisors(AppDbContext context, string message, string? url, string kind)
        {
            var advisorIds = context.Users
                .Where(u => u.IsActive && u.Rol!.RolName == DbSeeder.RoleAdvisor)
                .Select(u => u.UserId)
                .ToList();
            foreach (int id in advisorIds)
                AddOnce(context, id, message, url, kind);
        }

        // Igual que Add, pero no repite un aviso idéntico que el usuario todavía no leyó
        // (p. ej. 5 respuestas seguidas del asesor = 1 solo aviso "El asesor te respondió").
        public static void AddOnce(AppDbContext context, int userId, string message, string? url, string kind)
        {
            bool alreadyPending = context.Notifications.Any(n => n.UserId == userId && !n.IsRead && n.Message == message);
            if (!alreadyPending)
                Add(context, userId, message, url, kind);
        }
    }
}
