using InventoryManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementApi.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)           // ← Must reference the collection
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Index for SKU (unique)
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(t => t.SKU)
                      .IsUnique();
            });

            // Price precision
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(t => t.Price)
                      .HasPrecision(18, 2);
            });
        }
    }
}