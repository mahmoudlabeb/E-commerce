using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="RefreshToken"/>.
/// </summary>
public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(rt => rt.Id);

        builder.Property(rt => rt.Token)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(rt => rt.UserId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(rt => rt.CreatedOn)
               .HasDefaultValueSql("GETUTCDATE()");

        // Index for fast token lookup during authentication.
        builder.HasIndex(rt => rt.Token)
               .IsUnique();

        // Relationship is configured on ApplicationUserConfiguration.
    }
}
