using E_commerce.Data;
using E_commerce.Models;
using E_commerce.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace E_commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public OrderController(AppDbContext DbContext)
        {
            _dbContext = DbContext;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetOrdersByUserId()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("User ID not found in token.");

            var userId = Guid.Parse(userIdString);

            // Now fetch the user from DB using userId
            var user = await _dbContext.Users.FindAsync(userId);

            if (user == null)
                return NotFound("User not found.");

            var orders = await _dbContext.Orders.Where(o => o.UserId == userId).ToListAsync();
            if (orders == null || !orders.Any())
            {
                return NotFound();
            }
            return Ok(orders);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> CreateOrder([FromBody] OrderDto order)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("User ID not found in token.");

            var userId = Guid.Parse(userIdString);

            var user = await _dbContext.Users.FindAsync(userId);

            if (user == null)
                return NotFound("User not found.");

            // 1️⃣ Find the cart item
            var cartItem = await _dbContext.CartItems.FindAsync(order.CartId);
            if (cartItem == null)
                return NotFound(new { message = "Cart item not found." });

            // Extra safety: ensure cart item belongs to the user
            if (cartItem.UserId != userId)
                return Unauthorized(new { message = "This cart item does not belong to you." });

            // 2️⃣ Create a new order
            var newOrder = new Order
            {
                ProductId = order.ProductId,
                UserId = userId,
                Quantity = order.Quantity
            };

            await _dbContext.Orders.AddAsync(newOrder);

            // 3️⃣ Remove the cart item
            _dbContext.CartItems.Remove(cartItem);

            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Your order is confirmed" });
        }

    }
}
