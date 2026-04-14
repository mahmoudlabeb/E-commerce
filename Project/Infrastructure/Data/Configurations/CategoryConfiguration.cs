using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="Category"/>.
/// </summary>
public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
               .HasMaxLength(200)
               .IsRequired();

        builder.Property(c => c.Description)
               .HasMaxLength(1000);

        builder.Property(c => c.ImageUrl)
               .HasMaxLength(500);

        // Unique category names for cleaner URL slugs.
        builder.HasIndex(c => c.Name)
               .IsUnique();

        // ── Self-referencing hierarchy ─────────────────────────────────────────
        // Parent → Children: delete children when parent is deleted.
        builder.HasOne(c => c.ParentCategory)
               .WithMany(c => c.SubCategories)
               .HasForeignKey(c => c.ParentCategoryId)
               .OnDelete(DeleteBehavior.Restrict)   // Prevent accidental cascades
               .IsRequired(false);
    }
}
