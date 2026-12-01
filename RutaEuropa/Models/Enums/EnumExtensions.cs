using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace RutaEuropa.Models.Enums
{
    // Devuelve el texto en español de un valor de enum, leyendo su atributo [Display(Name = "...")].
    // Ejemplo: RequirementCondition.OnlyMinors.DisplayName() → "Solo menores de edad".
    public static class EnumExtensions
    {
        public static string DisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            return member?.GetCustomAttribute<DisplayAttribute>()?.Name ?? value.ToString();
        }
    }
}
