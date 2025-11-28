using Microsoft.EntityFrameworkCore;
using CenaTribute.Models;

namespace CenaTribute.Data
{
    public class WweDbContext : DbContext
    {
        public WweDbContext(DbContextOptions<WweDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<CenaFanMessage> CenaFanMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure primary keys
            modelBuilder.Entity<CenaFanMessage>()
                .HasKey(c => c.MessageId);
            
            modelBuilder.Entity<Feedback>()
                .HasKey(f => f.FeedbackId);
            
            modelBuilder.Entity<Product>()
                .HasKey(p => p.ProductId);
            
            modelBuilder.Entity<User>()
                .HasKey(u => u.UserId);
            
            modelBuilder.Entity<Cart>()
                .HasKey(c => c.CartId);

            // Seed initial data
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Name = "Admin", Email = "admin@wwe.com", Password = "admin123", Role = "Admin" },
                new User { UserId = 2, Name = "John Doe", Email = "user@example.com", Password = "user123", Role = "User" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "John Cena 'Never Give Up' T-Shirt", Description = "Official WWE John Cena T-Shirt with iconic 'Never Give Up' design. 100% Cotton. Available in multiple sizes.", Price = 1499m, ImagePath = "/images/cena-tshirt.jpg", Category = "Apparel" },
                new Product { ProductId = 2, Name = "John Cena Action Figure", Description = "Collectible 6-inch John Cena action figure with authentic WWE gear. Perfect for collectors and fans.", Price = 999m, ImagePath = "/images/cena-action-figure.jpg", Category = "Toys" },
                new Product { ProductId = 3, Name = "WWE Championship Replica Belt", Description = "Authentic replica of the WWE Championship belt. Made with premium materials. Display piece for true WWE fans.", Price = 8999m, ImagePath = "/images/wwe-championship-belt.jpg", Category = "Collectibles" },
                new Product { ProductId = 4, Name = "John Cena Wristband Set", Description = "Official 'Hustle, Loyalty, Respect' wristbands. Set of 3 wristbands in WWE colors.", Price = 499m, ImagePath = "/images/cena-wristbands.jpg", Category = "Accessories" },
                new Product { ProductId = 5, Name = "WWE Poster - John Cena", Description = "High-quality poster featuring John Cena. Perfect for room decoration. Size: 24x36 inches.", Price = 599m, ImagePath = "/images/cena-poster.jpg", Category = "Posters" },
                new Product { ProductId = 6, Name = "John Cena Cap", Description = "Official John Cena baseball cap with 'You Can't See Me' embroidery. Adjustable strap.", Price = 799m, ImagePath = "/images/cena-cap.jpg", Category = "Accessories" },
                new Product { ProductId = 7, Name = "John Cena Hoodie", Description = "Premium quality John Cena hoodie with 'Hustle Loyalty Respect' print. Warm and comfortable.", Price = 2499m, ImagePath = "/images/cena-hoodie.jpg", Category = "Apparel" }
            );
        }
    }
}

