using System.ComponentModel.DataAnnotations;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Models
{
    // Avance de un usuario en un requisito. Clave compuesta (UserId, RequirementId),
    // configurada en AppDbContext: un usuario tiene como máximo un registro por requisito.
    //
    // Desde las mejoras del equipo (bloque 2) el checklist y los documentos son UNA sola cosa:
    // el estudiante sube el archivo que prueba el requisito y el asesor lo aprueba o lo rechaza.
    public class UserRequirementProgress
    {
        public int UserId { get; set; }
        public User? User { get; set; }

        public int RequirementId { get; set; }
        public Requirement? Requirement { get; set; }

        // Se mantiene para el % de avance: es true solo cuando Status = Approved.
        [Display(Name = "Cumplido")]
        public bool IsCompleted { get; set; }

        [Display(Name = "Aprobado el")]
        public DateTime? CompletedAt { get; set; }

        [Display(Name = "Estado")]
        public ReviewStatus Status { get; set; } = ReviewStatus.NotSubmitted;

        // ---------- Archivo subido (se guarda en disco, fuera de wwwroot) ----------
        [StringLength(200)]
        [Display(Name = "Archivo")]
        public string? OriginalFileName { get; set; }   // nombre que tenía en la PC del estudiante (solo para mostrar)

        [StringLength(100)]
        public string? StoredFileName { get; set; }     // nombre seguro en el servidor (GUID + extensión)

        [StringLength(100)]
        public string? ContentType { get; set; }        // application/pdf, image/jpeg o image/png

        public long? FileSizeBytes { get; set; }

        [Display(Name = "Subido el")]
        public DateTime? UploadedAt { get; set; }

        // ---------- Revisión del asesor ----------
        [Display(Name = "Revisado el")]
        public DateTime? ReviewedAt { get; set; }

        [StringLength(100)]
        [Display(Name = "Revisado por")]
        public string? ReviewerName { get; set; }

        [StringLength(500)]
        [Display(Name = "Mensaje del asesor")]
        public string? ReviewNote { get; set; }
    }
}
