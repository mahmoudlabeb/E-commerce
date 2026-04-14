using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Project.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API configuration for <see cref="Order"/>.
/// </summary>
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.UserId)
               .HasMaxLength(450)
               .IsRequired();

        builder.Property(o => o.OrderDate)
               .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(o => o.SubTotal)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(o => o.DiscountAmount)
               .HasColumnType("decimal(18,2)")
               .HasDefaultValue(0m);

        builder.Property(o => o.TotalAmount)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

        builder.Property(o => o.ShippingAddress)
               .HasMaxLength(500)
               .IsRequired();

        builder.Property(o => o.TrackingNumber)
               .HasMaxLength(200);

        // Store enums as their integer value.
        builder.Property(o => o.Status)
               .HasConversion<int>()
               .HasDefaultValue(OrderStatus.Pending);

        builder.Property(o => o.PaymentMethod)
               .HasConversion<int>();

        builder.Property(o => o.PaymentStatus)
               .HasConversion<int>()
               .HasDefaultValue(PaymentStatus.Pending);

        // ── Relationships ─────────────────────────────────────────────────────

        builder.HasOne(o => o.User)
               .WithMany(u => u.Orders)
               .HasForeignKey(o => o.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.Items)
               .WithOne(oi => oi.Order)
               .HasForeignKey(oi => oi.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        // Index for querying orders by user or status.
        builder.HasIndex(o => o.UserId);
        builder.HasIndex(o => o.Status);
    }
}
