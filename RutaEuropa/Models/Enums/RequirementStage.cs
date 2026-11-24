using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.Enums
{
    // Etapa en la que se debe cumplir un requisito.
    public enum RequirementStage
    {
        [Display(Name = "Antes del viaje")]
        PreTravel = 1,

        [Display(Name = "Después de llegar")]
        PostArrival = 2
    }
}
