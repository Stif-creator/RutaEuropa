using System.ComponentModel.DataAnnotations;

namespace appMvcEf.Models.ViewModels
{
    public class ProductDateGroup
    {
        [DataType(DataType.Date)]
        public DateTime ProductDate { get; set; }
        public int ProductCount { get; set; }
    }
}
