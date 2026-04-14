namespace Project.Domain.Entities;

/// <summary>
/// Represents a single product line-item within an order.
/// Prices are snapshotted at order time so they remain accurate historically.
/// </summary>
public class OrderItem : BaseEntity
{
    // ── Foreign keys ─────────────────────────────────────────────────────────

    /// <summary>FK to the parent order.</summary>
    public int OrderId { get; set; }

    /// <summary>FK to the product purchased.</summary>
    public int ProductId { get; set; }

    // ── Pricing snapshot ──────────────────────────────────────────────────────

    /// <summary>Number of units purchased.</summary>
    public int Quantity { get; set; }

    /// <summary>Price per unit at the time the order was placed.</summary>
    public decimal UnitPrice { get; set; }

    // ── Computed helpers ─────────────────────────────────────────────────────

    /// <summary>Total cost of this line-item (quantity × unit price).</summary>
    public decimal LineTotal => Quantity * UnitPrice;

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>The parent order.</summary>
    public Order Order { get; set; } = null!;

    /// <summary>The product purchased in this line-item.</summary>
    public Product Product { get; set; } = null!;
}
