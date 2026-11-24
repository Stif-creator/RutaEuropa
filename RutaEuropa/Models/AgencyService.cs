using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Servicio que ofrece la agencia (asesoría, gestión de alojamiento...).
    public class AgencyService
    {
        [Key]
        public int AgencyServiceId { get; set; }

        [Required(ErrorMessage = "El nombre del servicio es obligatorio.")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 120 caracteres.")]
        [Display(Name = "Servicio")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "La descripción no puede superar 1000 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Description { get; set; }

        [Range(typeof(decimal), "0", "100000", ErrorMessage = "El precio debe ser un monto mayor o igual a 0.")]
        [Display(Name = "Precio (EUR)")]
        public decimal PriceEur { get; set; }

        [Display(Name = "Activo")]
        public bool IsActive { get; set; } = true;
    }
}
