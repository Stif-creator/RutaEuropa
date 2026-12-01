using System.ComponentModel.DataAnnotations;

namespace RutaEuropa.Models.Enums
{
    // Estado del documento de un requisito. El estudiante sube el archivo y el asesor (Admin) lo revisa.
    // Un requisito solo cuenta como CUMPLIDO cuando está Approved.
    public enum ReviewStatus
    {
        [Display(Name = "Falta subir")]
        NotSubmitted = 0,

        [Display(Name = "En revisión")]
        Submitted = 1,

        [Display(Name = "Aprobado")]
        Approved = 2,

        [Display(Name = "Rechazado")]
        Rejected = 3
    }
}
