using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.Enums
{
    // Tipo de costo: un "pago" sale del bolsillo; los "fondos" se deben tener/demostrar.
    // Se guarda en la BD como número entero (1 o 2).
    public enum CostType
    {
        [Display(Name = "Pago")]
        Payment = 1,

        [Display(Name = "Fondos a demostrar")]
        ProofOfFunds = 2
    }
}
