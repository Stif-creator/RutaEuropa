using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models
{
    // Registro de auditoría: QUIÉN hizo QUÉ y CUÁNDO. Lo consulta el Admin en /Admin/Audit.
    // No tiene FK a User a propósito: el registro debe conservarse tal cual aunque el usuario
    // cambie de nombre o se desactive (por eso se guarda una copia del nombre y del rol).
    public class AuditLog
    {
        [Key]
        public int AuditLogId { get; set; }

        [Display(Name = "Fecha")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int? UserId { get; set; }

        [StringLength(150)]
        [Display(Name = "Usuario")]
        public string UserName { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Rol")]
        public string Role { get; set; } = string.Empty;

        // Área del sistema: Acceso, Documentos, Chat, Catálogo, Usuarios, Configuración, Perfil, Presupuestos, Solicitudes.
        [StringLength(30)]
        [Display(Name = "Área")]
        public string Category { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Acción")]
        public string Action { get; set; } = string.Empty;
    }
}
