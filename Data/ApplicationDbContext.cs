
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WellBeingPharmacy.Models;

namespace WellBeingPharmacy.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Product and Category Tables
        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        // Order Tables
        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        // Customer Profile and Address Tables
        public DbSet<CustomerProfile> CustomerProfiles { get; set; }

        public DbSet<CustomerAddress> CustomerAddresses { get; set; }

        // Product Review Table
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Product Price Precision
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            // Product and Category Relationship
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order Total Precision
            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            // Order Item Price Precision
            modelBuilder.Entity<OrderItem>()
                .Property(o => o.Price)
                .HasPrecision(18, 2);

            // One Order can contain multiple Order Items
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // One Customer Profile can have multiple Addresses
            modelBuilder.Entity<CustomerProfile>()
                .HasMany(p => p.Addresses)
                .WithOne(a => a.CustomerProfile)
                .HasForeignKey(a => a.CustomerProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            // Each Identity User can have only one Customer Profile
            modelBuilder.Entity<CustomerProfile>()
                .HasIndex(p => p.UserId)
                .IsUnique();

            // Product and Review Relationship
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Product)
                .WithMany()
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent duplicate reviews by the same user
            // for the same product
            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.ProductId, r.UserId })
                .IsUnique();
        }
    }
}
