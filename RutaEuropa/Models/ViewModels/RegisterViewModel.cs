using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.ViewModels
{
    // Datos del formulario de registro. No incluye RolId: el rol lo decide el servidor
    // (siempre Student), así nadie puede registrarse como Admin enviando un campo extra.
    public class RegisterViewModel : IValidatableObject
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

        // Ruta Europa es solo para mayores de 18 años: se pide la fecha desde el registro.
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d).+$", ErrorMessage = "La contraseña debe tener al menos una letra y un número.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirma tu contraseña.")]
        [Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            DateTime today = DateTime.Today;
            if (BirthDate.HasValue)
            {
                if (BirthDate.Value > today.AddYears(-ProfileViewModel.MinimumAge))
                    yield return new ValidationResult("Debes ser mayor de 18 años para registrarte en Ruta Europa.", new[] { nameof(BirthDate) });
                else if (BirthDate.Value < today.AddYears(-100))
                    yield return new ValidationResult("La fecha de nacimiento no es razonable (más de 100 años).", new[] { nameof(BirthDate) });
            }
        }
    }
}
