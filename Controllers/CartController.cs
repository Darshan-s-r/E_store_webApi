using E_commerce.Data;
using E_commerce.Models;
using E_commerce.Models.Entities; 
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace E_commerce.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public CartController(AppDbContext DbContext)
        {
            _dbContext = DbContext;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetCartByUserId()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("User ID not found in token.");

            var userId = Guid.Parse(userIdString);

            // Now fetch the user from DB using userId
            var user = await _dbContext.Users.FindAsync(userId);

            if (user == null)
                return NotFound("User not found.");

            var cartItems = await _dbContext.CartItems
               .Where(c => c.UserId == userId)
               .Join(
                   _dbContext.Products,
                   cart => cart.ProductId,
                   product => product.Id,
                   (cart, product) => new
                   {
                       cart.Id,
                       Product = new
                       {
                           product.Id,
                           product.Name,
                           product.Description,
                           product.Price,
                           product.ImageUrl
                       }
                   }
               )
               .ToListAsync();
            if(cartItems == null || !cartItems.Any())
            {
                return NotFound();
            }

            return Ok(cartItems);
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> AddToCart([FromBody] CartDto cartItem)
        {
            // 1. Get userId from JWT
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("User ID not found in token.");

            var userId = Guid.Parse(userIdString);

            // 2. Validate product exists
            var productExists = await _dbContext.Products.AnyAsync(p => p.Id == cartItem.ProductId);
            if (!productExists)
                return NotFound(new { message = "Product not found" });

            // 3. Check if same product already in cart for this user
            var existingCartItem = await _dbContext.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == cartItem.ProductId);

            if (existingCartItem != null)
            {
                return Ok(new { message = "already exists in cart" });
            }

            // 4. Add new cart item
            var newCartItem = new CartItem
            {
                ProductId = cartItem.ProductId,
                UserId = userId
            };

            await _dbContext.CartItems.AddAsync(newCartItem);
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = $"added to cart" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromCart(Guid id)
        {
            var cartItem = _dbContext.CartItems.Find(id);
            if (cartItem == null)
            {
                return NotFound();
            }
             _dbContext.CartItems.Remove(cartItem);
            await _dbContext.SaveChangesAsync();
            return Ok("Premoved from the cart");
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> ClearCart()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("User ID not found in token.");
            var userId = Guid.Parse(userIdString);
            var cartItems = _dbContext.CartItems.Where(c => c.UserId == userId);
            _dbContext.CartItems.RemoveRange(cartItems);
            await _dbContext.SaveChangesAsync();
            return Ok(new {message = "Cart cleared" });
        }
    }
}
