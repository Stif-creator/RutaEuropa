using System.ComponentModel.DataAnnotations;

namespace appMvcEf.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [StringLength(50, ErrorMessage = "{0} must be: minimum {2} and maximum {1}", MinimumLength = 3)]
        public string Name { get; set; }
        public ICollection<Product>? Products { get; set; }
    }
}
