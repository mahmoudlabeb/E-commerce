using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="Wishlist"/>.
/// </summary>
public class WishlistConfiguration : IEntityTypeConfiguration<Wishlist>
{
    public void Configure(EntityTypeBuilder<Wishlist> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.UserId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(w => w.AddedAt)
               .HasDefaultValueSql("GETUTCDATE()");

        // ── Relationships ─────────────────────────────────────────────────────

        builder.HasOne(w => w.User)
               .WithMany(u => u.WishlistItems)
               .HasForeignKey(w => w.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        // Product cascade on ProductConfiguration.

        // A user can only save a product once.
        builder.HasIndex(w => new { w.UserId, w.ProductId })
               .IsUnique();
    }
}
