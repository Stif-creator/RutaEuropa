using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Usuario del sistema. La contraseña NUNCA se guarda: solo su hash.
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(150, ErrorMessage = "El correo no puede superar 150 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        // FK hacia Rol (N–1)
        [Display(Name = "Rol")]
        public int RolId { get; set; }
        public Rol? Rol { get; set; }

        [Display(Name = "Fecha de registro")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Activo")]
        public bool IsActive { get; set; } = true;

        // Solo para asesores: true = está en su turno de trabajo y atiende el chat grupal.
        // Cada asesor lo cambia desde su panel ("Entrar en turno" / "Salir de turno").
        [Display(Name = "En turno")]
        public bool IsOnDuty { get; set; }

        // 1–1 con su perfil de estudiante
        public StudentProfile? StudentProfile { get; set; }

        public ICollection<UserRequirementProgress>? RequirementProgress { get; set; }
        public ICollection<UserDocument>? Documents { get; set; }
        public ICollection<BudgetEstimate>? BudgetEstimates { get; set; }
        public ICollection<AdvisorRequest>? AdvisorRequests { get; set; }
    }
}
