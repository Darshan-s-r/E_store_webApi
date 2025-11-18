using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Required]
        public Guid UserId { get; set; }
    }
}
