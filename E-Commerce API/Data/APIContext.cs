using E_Commerce_API.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_API.Data
{
    public class APIContext : DbContext
    {
        public APIContext(DbContextOptions<APIContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    ProductName = "Wireless Mechanical Keyboard",
                    ProductDescription = "Hot-swappable RGB keyboard with linear switches and a 75% layout.",
                    ProductPrice = 89.99m
                },
                new Product
                {
                    ProductId = 2,
                    ProductName = "Ultra-Wide Gaming Monitor",
                    ProductDescription = "34-inch curved display with a 144Hz refresh rate and 1ms response time.",
                    ProductPrice = 349.50m
                },
                new Product
                {
                    ProductId = 3,
                    ProductName = "Ergonomic Wireless Mouse",
                    ProductDescription = "High-precision optical mouse with a thumb rest and programmable side buttons.",
                    ProductPrice = 77.99m
                });

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Cart>()
                .HasIndex(cart => cart.UserId)
                .IsUnique();

            modelBuilder.Entity<Cart>()
                .HasOne(cart => cart.User)
                .WithOne(user => user.Cart)
                .HasForeignKey<Cart>(cart => cart.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasIndex(item => new { item.CartId, item.ProductId })
                .IsUnique();

            modelBuilder.Entity<CartItem>()
                .HasOne(item => item.Cart)
                .WithMany(cart => cart.Items)
                .HasForeignKey(item => item.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(item => item.Product)
                .WithMany()
                .HasForeignKey(item => item.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
