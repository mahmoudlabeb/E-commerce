namespace Project.Domain.Entities;

/// <summary>
/// Represents a completed or in-progress customer order.
/// </summary>
public class Order : BaseEntity
{
    // ── Ownership ─────────────────────────────────────────────────────────────

    /// <summary>FK to the user who placed the order.</summary>
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    // ── Dates ─────────────────────────────────────────────────────────────────

    /// <summary>UTC timestamp when the order was placed.</summary>
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // ── Totals ────────────────────────────────────────────────────────────────

    /// <summary>Total before any discount is applied.</summary>
    public decimal SubTotal { get; set; }

    /// <summary>Amount deducted by a promo code.</summary>
    public decimal DiscountAmount { get; set; } = 0m;

    /// <summary>Final amount charged (SubTotal − DiscountAmount).</summary>
    public decimal TotalAmount { get; set; }

    // ── Status ────────────────────────────────────────────────────────────────

    /// <summary>Current fulfilment status of the order.</summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>Current payment status of the order.</summary>
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    // ── Shipping & payment ────────────────────────────────────────────────────

    /// <summary>Full shipping address for this order.</summary>
    [MaxLength(500)]
    public string ShippingAddress { get; set; } = string.Empty;

    /// <summary>Payment method chosen at checkout.</summary>
    public PaymentMethod PaymentMethod { get; set; }

    /// <summary>Carrier-supplied tracking number. Populated when shipped.</summary>
    [MaxLength(200)]
    public string? TrackingNumber { get; set; }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>The user who placed this order.</summary>
    public ApplicationUser User { get; set; } = null!;

    /// <summary>Individual line-items in this order.</summary>
    public ICollection<OrderItem> Items { get; set; } = [];
}
