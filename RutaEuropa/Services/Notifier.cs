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
