namespace Project.Domain.Entities;

/// <summary>
/// Represents a single line-item inside a shopping cart.
/// </summary>
public class CartItem : BaseEntity
{
    // ── Foreign keys ─────────────────────────────────────────────────────────

    /// <summary>FK to the parent cart.</summary>
    public int CartId { get; set; }

    /// <summary>FK to the product being added.</summary>
    public int ProductId { get; set; }

    // ── Pricing snapshot ──────────────────────────────────────────────────────

    /// <summary>Number of units the customer wants to purchase.</summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Price per unit at the time the item was added to the cart.
    /// Snapshotted to avoid price drift between add and checkout.
    /// </summary>
    public decimal UnitPrice { get; set; }

    // ── Computed helpers ─────────────────────────────────────────────────────

    /// <summary>Total cost of this line-item (quantity × unit price).</summary>
    public decimal LineTotal => Quantity * UnitPrice;

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>The parent cart.</summary>
    public Cart Cart { get; set; } = null!;

    /// <summary>The product referenced by this line-item.</summary>
    public Product Product { get; set; } = null!;
}
