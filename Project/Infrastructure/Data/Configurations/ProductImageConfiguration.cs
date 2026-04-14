using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="ProductImage"/>.
/// </summary>
public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.HasKey(pi => pi.Id);

        builder.Property(pi => pi.ImageUrl)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(pi => pi.IsMain)
               .HasDefaultValue(false);

        // Relationship is defined on ProductConfiguration.
    }
}
