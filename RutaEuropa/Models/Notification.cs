using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Aviso dentro de la app (campanita). Ej.: "Tu documento fue aprobado", "El asesor te respondió".
    // No se envían correos: solo se muestran al entrar al sistema.
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "Aviso")]
        public string Message { get; set; } = string.Empty;

        // Página a la que lleva el aviso al hacer clic (siempre una ruta local, p. ej. "/Checklist").
        [StringLength(200)]
        public string? Url { get; set; }

        // Ícono simple para distinguir el tipo: "check", "x", "message", "warning".
        [StringLength(20)]
        public string Kind { get; set; } = "info";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; }
    }
}
