using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="Review"/>.
/// </summary>
public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.UserId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(r => r.Rating)
               .IsRequired();

        // DB-level check constraint to enforce 1–5 star rating.
        builder.ToTable(t =>
            t.HasCheckConstraint("CK_Review_Rating", "[Rating] BETWEEN 1 AND 5"));

        builder.Property(r => r.Comment)
               .HasMaxLength(2000);

        builder.Property(r => r.CreatedAt)
               .HasDefaultValueSql("GETUTCDATE()");

        // ── Relationships ─────────────────────────────────────────────────────

        builder.HasOne(r => r.User)
               .WithMany(u => u.Reviews)
               .HasForeignKey(r => r.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        // Product cascade is configured on ProductConfiguration.

        // One review per user per product.
        builder.HasIndex(r => new { r.UserId, r.ProductId })
               .IsUnique();
    }
}
