using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models
{
    public class CreateProductDto
    {
        [Required]
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        [Required]
        public double Price { get; set; }
      
        public int Stock { get; set; }
        [Url]
        public string ImageUrl { get; set; } = "";
    }
}
