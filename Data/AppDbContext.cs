using E_commerce.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace E_commerce.Data
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        
          public DbSet<Product> Products { get; set; }
          public DbSet<CartItem> CartItems { get; set; }
          public DbSet<Order> Orders { get; set; }

    }
}
