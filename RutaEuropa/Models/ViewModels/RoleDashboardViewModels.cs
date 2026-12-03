using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.ViewModels
{
    // ---------- Panel del asesor ----------
    public class AdvisorDashboardViewModel
    {
        public int DocumentsToReview { get; set; }
        public int UnreadMessages { get; set; }
        public int NewRequests { get; set; }
        public int ActiveStudents { get; set; }
        public List<AdvisorPendingItem> OldestPendingDocuments { get; set; } = new();
        public List<AdvisorPendingItem> StudentsWaitingReply { get; set; } = new();

        // Turnos (chat grupal)
        public bool IAmOnDuty { get; set; }
        public List<AdvisorTeamMember> Team { get; set; } = new();
    }

    public class AdvisorTeamMember
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsOnDuty { get; set; }
        public bool IsMe { get; set; }
    }

    public class AdvisorPendingItem
    {
        public int StudentUserId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime At { get; set; }
    }

    // ---------- Formulario del Admin para crear una cuenta de asesor ----------
    public class CreateAdvisorViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(150, ErrorMessage = "El correo no puede superar 150 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña inicial es obligatoria.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "La contraseña debe tener al menos una letra y un número.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña inicial")]
        public string Password { get; set; } = string.Empty;
    }

    // ---------- Página de auditoría del Admin ----------
    public class AuditPageViewModel
    {
        public string? Category { get; set; }
        public string? Role { get; set; }
        public string? Search { get; set; }
        public int Days { get; set; } = 7;
        public int Page { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int TotalItems { get; set; }
        public List<AuditLog> Items { get; set; } = new();
        public List<AuditCategoryCount> ByCategory { get; set; } = new();
    }

    public class AuditCategoryCount
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
