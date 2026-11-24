using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Configuración editable por el Admin, guardada como pares clave/valor.
    // Ejemplo: Key = "EurToBobRate" (tipo de cambio EUR→BOB).
    public class AppSetting
    {
        [Key]
        [StringLength(50)]
        [Display(Name = "Clave")]
        public string Key { get; set; } = string.Empty;

        [Required(ErrorMessage = "El valor es obligatorio.")]
        [StringLength(200, ErrorMessage = "El valor no puede superar 200 caracteres.")]
        [Display(Name = "Valor")]
        public string Value { get; set; } = string.Empty;

        [Display(Name = "Actualizado el")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
