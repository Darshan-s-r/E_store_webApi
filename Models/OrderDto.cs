using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models
{
    public class OrderDto
    {
        [Required]
        public Guid ProductId { get; set; }
        [Required]
        public Guid CartId { get; set; }
        [Required]
        public int Quantity { get; set; } = 1;

    }
}
