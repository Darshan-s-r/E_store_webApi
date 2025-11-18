namespace E_commerce.Models
{
    public class OrderWithProductDto
    {
        public Guid OrderId { get; set; }
        public int Quantity { get; set; }

        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string Description { get; set; } = "";
        public double Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = "";
    }
}
