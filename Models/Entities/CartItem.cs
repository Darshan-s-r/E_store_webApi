using System.ComponentModel.DataAnnotations;

namespace E_commerce.Models.Entities
{
    public class CartItem
    {
        public Guid Id { get; set; }
        [Required]
        public Guid ProductId { get; set; }
        [Required]
        public Guid UserId { get; set; }   // cart per user
    }
}
