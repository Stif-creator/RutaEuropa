using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.ViewModels
{
    // Contadores del panel administrativo (activos / total).
    public class AdminDashboardViewModel
    {
        public int CoursesActive { get; set; }
        public int CoursesTotal { get; set; }
        public int ServicesActive { get; set; }
        public int ServicesTotal { get; set; }
        public int CostItemsActive { get; set; }
        public int CostItemsTotal { get; set; }
        public int RequirementsActive { get; set; }
        public int RequirementsTotal { get; set; }
        public int OfficialSources { get; set; }
        public int Students { get; set; }
        public int NewAdvisorRequests { get; set; }

        // Documentos subidos por estudiantes que esperan la revisión del asesor.
        public int DocumentsToReview { get; set; }

        // Mensajes de estudiantes en el chat que el asesor aún no leyó.
        public int UnreadChatMessages { get; set; }

        // Cuántos datos del catálogo siguen "⚠ Sin verificar".
        public int UnverifiedItems { get; set; }
        public decimal? EurToBobRate { get; set; }
    }

    // Formulario del tipo de cambio EUR → BOB.
    public class SettingsViewModel
    {
        [Required(ErrorMessage = "Indica el tipo de cambio.")]
        [Range(typeof(decimal), "0.01", "1000", ErrorMessage = "El tipo de cambio debe estar entre 0.01 y 1000.")]
        [Display(Name = "1 EUR equivale a (Bs.)")]
        public decimal? EurToBobRate { get; set; }

        [Required(ErrorMessage = "Indica las semanas mínimas.")]
        [Range(1, 52, ErrorMessage = "Las semanas mínimas deben estar entre 1 y 52.")]
        [Display(Name = "Semanas mínimas de curso para poder trabajar")]
        public int? MinWeeksForWorkPermission { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public DateTime? MinWeeksUpdatedAt { get; set; }
    }

    // Fila de la lista de usuarios (solo lectura, sin el hash de la contraseña).
    public class UserListItemViewModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RolName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
