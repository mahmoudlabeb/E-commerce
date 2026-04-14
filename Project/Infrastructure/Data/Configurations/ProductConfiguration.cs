using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="Product"/>.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
               .HasMaxLength(300)
               .IsRequired();

        builder.Property(p => p.Description)
               .HasMaxLength(5000);

        builder.Property(p => p.Price)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(p => p.StockQuantity)
               .HasDefaultValue(0);

        builder.Property(p => p.IsActive)
               .HasDefaultValue(true);

        builder.Property(p => p.CreatedAt)
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(p => p.SellerId)
               .HasMaxLength(450)
               .IsRequired();

        // ── Relationships ─────────────────────────────────────────────────────

        // Seller: Restrict so deleting a user doesn't cascade-delete products.
        builder.HasOne(p => p.Seller)
               .WithMany()
               .HasForeignKey(p => p.SellerId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Images)
               .WithOne(pi => pi.Product)
               .HasForeignKey(pi => pi.ProductId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Reviews)
               .WithOne(r => r.Product)
               .HasForeignKey(r => r.ProductId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.WishlistItems)
               .WithOne(w => w.Product)
               .HasForeignKey(w => w.ProductId)
               .OnDelete(DeleteBehavior.Cascade);

        // Full-text search index candidates.
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.SellerId);
    }
}
