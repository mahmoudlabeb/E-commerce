using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="PromoCode"/>.
/// </summary>
public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCode>
{
    public void Configure(EntityTypeBuilder<PromoCode> builder)
    {
        builder.HasKey(pc => pc.Id);

        builder.Property(pc => pc.Code)
               .HasMaxLength(50)
               .IsRequired();

        // Codes must be unique across the system.
        builder.HasIndex(pc => pc.Code)
               .IsUnique();

        builder.Property(pc => pc.DiscountPercentage)
               .HasColumnType("decimal(5,2)")
               .IsRequired();

        builder.Property(pc => pc.MaxUsage)
               .IsRequired();

        builder.Property(pc => pc.CurrentUsage)
               .HasDefaultValue(0);

        builder.Property(pc => pc.IsActive)
               .HasDefaultValue(true);

        builder.Property(pc => pc.ExpiryDate)
               .IsRequired();
    }
}
