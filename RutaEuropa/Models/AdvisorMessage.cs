using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Mensaje del chat entre un estudiante y el asesor (Admin).
    // Cada estudiante tiene UNA conversación: todos los mensajes con el mismo StudentUserId.
    public class AdvisorMessage
    {
        [Key]
        public int AdvisorMessageId { get; set; }

        // Dueño de la conversación (siempre el estudiante), N–1 con User.
        public int StudentUserId { get; set; }
        public User? Student { get; set; }

        // Quién escribió el mensaje (el estudiante o un Admin), N–1 con User.
        public int SenderUserId { get; set; }
        public User? Sender { get; set; }

        // true si lo escribió el asesor; así no hay que consultar el rol para dibujar la burbuja.
        public bool IsFromAdvisor { get; set; }

        [Required(ErrorMessage = "Escribe un mensaje.")]
        [StringLength(2000, MinimumLength = 1, ErrorMessage = "El mensaje debe tener entre 1 y 2000 caracteres.")]
        [Display(Name = "Mensaje")]
        public string Body { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.Now;

        // Cuándo lo leyó el destinatario (null = no leído). Sirve para los contadores de "sin leer".
        public DateTime? ReadAt { get; set; }
    }
}
