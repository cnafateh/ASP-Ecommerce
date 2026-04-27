using Ecommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Registering Domain Entities in DbContext
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // -----------------------------------------------------------
        // Product Configuration
        // -----------------------------------------------------------
        modelBuilder.Entity<Product>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            // Setting precision for Decimal price (18 digits total, 2 after decimal point)
            builder.Property(x => x.Price)
                .HasColumnType("decimal(18,2)");
        });

        // -----------------------------------------------------------
        // Category Configuration
        // -----------------------------------------------------------
        modelBuilder.Entity<Category>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            // One Category to Many Products relationship
            builder.HasMany(x => x.Products)
                .WithOne(p => p.Category)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // -----------------------------------------------------------
        // Cart Configuration
        // -----------------------------------------------------------
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.Id);

            // One-to-One relationship between User and Cart
            // If a User is deleted, their Cart will be deleted (Cascade)
            entity.HasOne<User>()
                  .WithOne()
                  .HasForeignKey<Cart>(c => c.UserId)
                  .OnDelete(DeleteBehavior.Cascade);

            // One-to-Many relationship between Cart and CartItems
            entity.HasMany(c => c.Items)
                  .WithOne()
                  .HasForeignKey(ci => ci.CartId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // -----------------------------------------------------------
        // CartItem Configuration
        // -----------------------------------------------------------
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(ci => ci.Id);

            entity.Property(ci => ci.Quantity)
                .IsRequired();

            // Link to Product (Using Guid ProductId)
            // Prevent Product deletion if it's inside any Cart
            entity.HasOne(ci => ci.Product)
                  .WithMany()
                  .HasForeignKey(ci => ci.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
