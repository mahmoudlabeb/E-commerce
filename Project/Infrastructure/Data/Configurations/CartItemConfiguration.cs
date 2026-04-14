using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="CartItem"/>.
/// </summary>
public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.HasKey(ci => ci.Id);

        builder.Property(ci => ci.Quantity)
               .IsRequired();

        builder.Property(ci => ci.UnitPrice)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        // ── Relationships ─────────────────────────────────────────────────────

        // Cart → CartItem: cascade defined on CartConfiguration.
        // Product → CartItem: Restrict so deleting a product doesn't cascade.
        builder.HasOne(ci => ci.Product)
               .WithMany(p => p.CartItems)
               .HasForeignKey(ci => ci.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        // A product should appear at most once per cart.
        builder.HasIndex(ci => new { ci.CartId, ci.ProductId })
               .IsUnique();
    }
}
