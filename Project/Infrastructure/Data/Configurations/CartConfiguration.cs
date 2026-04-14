using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="Cart"/>.
/// </summary>
public class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.UserId)
               .HasMaxLength(450);

        builder.Property(c => c.GuestSessionId)
               .HasMaxLength(100);

        builder.Property(c => c.CreatedAt)
               .HasDefaultValueSql("GETUTCDATE()");

        // ── Relationships ─────────────────────────────────────────────────────

        // User FK is nullable (guest carts have no user).
        builder.HasOne(c => c.User)
               .WithMany(u => u.Carts)
               .HasForeignKey(c => c.UserId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Cascade);

        // Applied promo code — nullable.
        builder.HasOne(c => c.AppliedPromoCode)
               .WithMany(pc => pc.Carts)
               .HasForeignKey(c => c.AppliedPromoCodeId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(c => c.Items)
               .WithOne(ci => ci.Cart)
               .HasForeignKey(ci => ci.CartId)
               .OnDelete(DeleteBehavior.Cascade);

        // Index to quickly find a user's active cart.
        builder.HasIndex(c => c.UserId);
        builder.HasIndex(c => c.GuestSessionId);
    }
}
