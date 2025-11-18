using Microsoft.OpenApi.MicrosoftExtensions;
using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models.Entities
{
    public class Product
    {
        public Guid Id { get; set; }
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
