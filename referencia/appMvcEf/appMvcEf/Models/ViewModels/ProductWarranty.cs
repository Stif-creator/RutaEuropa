using Microsoft.AspNetCore.Mvc.Rendering;

namespace appMvcEf.Models.ViewModels
{
    public class ProductWarranty
    {
        public Product? Product { get; set; }
        public Warranty? Warranty { get; set; }
        public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}
