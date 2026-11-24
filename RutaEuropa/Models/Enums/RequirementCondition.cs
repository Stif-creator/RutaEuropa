using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.Enums
{
    // Condición que decide si un requisito aplica al perfil del estudiante.
    public enum RequirementCondition
    {
        [Display(Name = "Siempre")]
        Always = 0,

        [Display(Name = "Solo menores de edad")]
        OnlyMinors = 1,

        [Display(Name = "Solo si tuvo un rechazo de visa previo")]
        OnlyIfPreviousRefusal = 2,

        [Display(Name = "Solo si planea trabajar")]
        OnlyIfPlansToWork = 3
    }
}
