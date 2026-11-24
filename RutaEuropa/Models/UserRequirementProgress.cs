using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Avance de un usuario en un requisito. Clave compuesta (UserId, RequirementId),
    // configurada en AppDbContext: un usuario tiene como máximo un registro por requisito.
    public class UserRequirementProgress
    {
        public int UserId { get; set; }
        public User? User { get; set; }

        public int RequirementId { get; set; }
        public Requirement? Requirement { get; set; }

        [Display(Name = "Completado")]
        public bool IsCompleted { get; set; }

        [Display(Name = "Completado el")]
        public DateTime? CompletedAt { get; set; }
    }
}
