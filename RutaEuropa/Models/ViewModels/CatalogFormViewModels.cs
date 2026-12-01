using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RutaEuropa.Models.ViewModels
{
    // ViewModels de los formularios del catálogo (patrón ProductWarranty de clase):
    // la entidad + el combo de fuentes oficiales. El combo no se valida: lo llena el controlador.
    // Ojo: aunque el formulario mande un Id, el controlador usa el id de la RUTA y copia
    // los campos uno por uno, así nadie puede cambiar otro registro (sobre-posting).

    public class CourseFormViewModel
    {
        public Course Course { get; set; } = new();
        [ValidateNever] public SelectList? Sources { get; set; }
    }

    public class CostItemFormViewModel
    {
        public CostItem CostItem { get; set; } = new();
        [ValidateNever] public SelectList? Sources { get; set; }
    }

    public class RequirementFormViewModel
    {
        public Requirement Requirement { get; set; } = new();
        [ValidateNever] public SelectList? Sources { get; set; }
    }
}
