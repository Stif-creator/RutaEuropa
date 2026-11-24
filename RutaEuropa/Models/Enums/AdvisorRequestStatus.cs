using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.Enums
{
    // Estado de una solicitud de contacto con el asesor.
    public enum AdvisorRequestStatus
    {
        [Display(Name = "Nueva")]
        New = 0,

        [Display(Name = "Atendida")]
        Attended = 1
    }
}
