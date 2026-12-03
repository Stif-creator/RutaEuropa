using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RutaEuropa.Models.ViewModels
{
    // Pantalla de una conversación (la usan el estudiante y el asesor).
    public class ChatViewModel
    {
        public int StudentUserId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string? StudentEmail { get; set; }

        // true = la está viendo el asesor (Admin); false = el propio estudiante.
        public bool IsAdvisorView { get; set; }

        public List<ChatMessageViewModel> Messages { get; set; } = new();

        // Integrantes del "grupo" (asesores activos) con su estado de turno.
        public List<ChatAdvisorViewModel> Advisors { get; set; } = new();

        // Último asesor que respondió (para que el equipo sepa quién lo está atendiendo).
        public string? LastAdvisorName { get; set; }
        public DateTime? LastAdvisorAt { get; set; }

        // Id del último mensaje mostrado: la página pide al servidor solo los posteriores.
        public int LastMessageId => Messages.Count == 0 ? 0 : Messages[^1].Id;

        [Required(ErrorMessage = "Escribe un mensaje.")]
        [StringLength(2000, ErrorMessage = "El mensaje no puede superar 2000 caracteres.")]
        [Display(Name = "Mensaje")]
        public string? NewMessage { get; set; }
    }

    // Un mensaje tal como se manda a la vista o al JavaScript (JSON). Sin datos de más.
    public class ChatMessageViewModel
    {
        public int Id { get; set; }
        public string Body { get; set; } = string.Empty;
        public bool FromAdvisor { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SentAt { get; set; } = string.Empty; // ya formateado "dd/MM/yyyy HH:mm"

        // Para dibujar la burbuja de cada asesor con su color e iniciales (como un grupo de WhatsApp).
        public int SenderId { get; set; }
        public string Initials { get; set; } = string.Empty;
    }

    // Integrante asesor del chat grupal.
    public class ChatAdvisorViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public bool IsOnDuty { get; set; }
    }

    // Fila de la bandeja del asesor: una por estudiante con conversación.
    public class ChatInboxItemViewModel
    {
        public int StudentUserId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentEmail { get; set; } = string.Empty;
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastMessageAt { get; set; }
        public bool LastFromAdvisor { get; set; }
        public int Unread { get; set; }

        // Quién respondió por última vez (null = nadie todavía).
        public string? LastAdvisorName { get; set; }
        public DateTime? LastAdvisorAt { get; set; }
    }

    public class ChatInboxViewModel
    {
        public List<ChatInboxItemViewModel> Conversations { get; set; } = new();

        // Combo para iniciar una conversación con cualquier estudiante activo.
        public SelectList? Students { get; set; }
    }
}
