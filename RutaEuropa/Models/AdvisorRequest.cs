using System.ComponentModel.DataAnnotations;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Models
{
    // Solicitud de contacto con un asesor de la agencia.
    public class AdvisorRequest
    {
        [Key]
        public int AdvisorRequestId { get; set; }

        // Opcional: permite (si se decide) recibir solicitudes de visitantes.
        public int? UserId { get; set; }
        public User? User { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [StringLength(150, ErrorMessage = "El correo no puede superar 150 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "El teléfono no puede superar 20 caracteres.")]
        [RegularExpression(@"^\+?[0-9 ]{7,20}$", ErrorMessage = "El teléfono solo puede tener números, espacios y un + inicial.")]
        [Display(Name = "Teléfono")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "El mensaje es obligatorio.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "El mensaje debe tener entre 10 y 2000 caracteres.")]
        [Display(Name = "Mensaje")]
        public string Message { get; set; } = string.Empty;

        [Display(Name = "Estado")]
        public AdvisorRequestStatus Status { get; set; } = AdvisorRequestStatus.New;

        [Display(Name = "Enviada el")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
