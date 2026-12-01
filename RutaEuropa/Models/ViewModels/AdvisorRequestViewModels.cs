using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.ViewModels
{
    // Formulario "Contactar a un asesor". No tiene UserId ni Status: los pone el servidor.
    public class AdvisorRequestFormViewModel
    {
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
        [RegularExpression(@"^\+?[0-9 ]{7,20}$", ErrorMessage = "El teléfono solo puede tener números, espacios y un + inicial (mínimo 7 dígitos).")]
        [Display(Name = "Teléfono (opcional)")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "Escribe tu consulta.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "El mensaje debe tener entre 10 y 2000 caracteres.")]
        [Display(Name = "¿En qué te podemos ayudar?")]
        public string Message { get; set; } = string.Empty;
    }

    // Página del estudiante: formulario + sus solicitudes anteriores.
    public class AdvisorContactPageViewModel
    {
        public AdvisorRequestFormViewModel Form { get; set; } = new();
        public List<AdvisorRequest> MyRequests { get; set; } = new();
    }
}
