using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Rol del usuario: "Admin" o "Student". Un rol tiene muchos usuarios (1–N).
    public class Rol
    {
        [Key]
        public int RolId { get; set; }

        [Required(ErrorMessage = "El nombre del rol es obligatorio.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "El rol debe tener entre 3 y 30 caracteres.")]
        [Display(Name = "Rol")]
        public string RolName { get; set; } = string.Empty;

        public ICollection<User>? Users { get; set; }
    }
}
