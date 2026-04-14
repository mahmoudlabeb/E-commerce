namespace Project.Domain.Entities;

/// <summary>
/// Represents a discount promo code that can be applied to a cart.
/// </summary>
public class PromoCode : BaseEntity
{
    /// <summary>Unique promo code string entered by the customer.</summary>
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    /// <summary>Percentage discount to apply (0–100).</summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>UTC expiry date after which the code is no longer valid.</summary>
    public DateTime ExpiryDate { get; set; }

    /// <summary>Maximum number of times this code can be used globally.</summary>
    public int MaxUsage { get; set; }

    /// <summary>Number of times this code has already been used.</summary>
    public int CurrentUsage { get; set; } = 0;

    /// <summary>Whether this promo code is currently active.</summary>
    public bool IsActive { get; set; } = true;

    // ── Computed helpers ─────────────────────────────────────────────────────

    /// <summary>
    /// Returns true when the code is active, not expired, and still has remaining uses.
    /// </summary>
    public bool IsValid =>
        IsActive &&
        DateTime.UtcNow <= ExpiryDate &&
        CurrentUsage < MaxUsage;

    // ── Navigation ───────────────────────────────────────────────────────────

    /// <summary>Carts that have this promo code applied.</summary>
    public ICollection<Cart> Carts { get; set; } = [];
}
