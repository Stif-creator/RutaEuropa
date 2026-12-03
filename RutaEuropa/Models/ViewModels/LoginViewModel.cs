using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.ViewModels
{
    // Datos del formulario de inicio de sesión (solo lo que la pantalla necesita).
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingresa tu correo.")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingresa tu contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        // Página a la que volver después de entrar (si el usuario venía de una página protegida).
        public string? ReturnUrl { get; set; }

        // Login en dos pasos (como Teams): "email" = solo el correo; "method" = elegir huella o contraseña.
        // Lo decide el servidor (no se lee del formulario).
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public string Step { get; set; } = "email";

        // true si esta cuenta tiene al menos una huella registrada → se ofrece "Usar mi huella" primero.
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public bool HasPasskey { get; set; }
    }
}
