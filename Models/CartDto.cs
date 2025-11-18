using E_commerce.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models
{
    public class CartDto
    {
        [Required]
        public Guid ProductId { get; set; }
    }
}
