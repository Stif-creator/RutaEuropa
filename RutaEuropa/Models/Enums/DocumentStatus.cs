using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.Enums
{
    // Estado de preparación de un documento del estudiante.
    public enum DocumentStatus
    {
        [Display(Name = "Pendiente")]
        Pending = 0,

        [Display(Name = "En proceso")]
        InProgress = 1,

        [Display(Name = "Listo")]
        Ready = 2
    }
}
