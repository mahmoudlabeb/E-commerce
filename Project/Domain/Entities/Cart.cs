namespace Project.Domain.Entities;

/// <summary>
/// Represents a shopping cart. Supports both authenticated users
/// and anonymous guests (identified by a session GUID).
/// </summary>
public class Cart : BaseEntity
{
    // ── Ownership ─────────────────────────────────────────────────────────────

    /// <summary>
    /// FK to the authenticated user who owns this cart.
    /// Null for guest carts.
    /// </summary>
    [MaxLength(450)]
    public string? UserId { get; set; }

    /// <summary>
    /// A unique session identifier for guest (unauthenticated) carts.
    /// Null once the cart is associated with a logged-in user.
    /// </summary>
    [MaxLength(100)]
    public string? GuestSessionId { get; set; }

    // ── Applied discount ──────────────────────────────────────────────────────

    /// <summary>
    /// FK to the promo code currently applied to this cart.
    /// Null means no discount is applied.
    /// </summary>
    public int? AppliedPromoCodeId { get; set; }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>The authenticated user who owns this cart (if any).</summary>
    public ApplicationUser? User { get; set; }

    /// <summary>The promo code applied to this cart (if any).</summary>
    public PromoCode? AppliedPromoCode { get; set; }

    /// <summary>The individual line-items in this cart.</summary>
    public ICollection<CartItem> Items { get; set; } = [];
}
