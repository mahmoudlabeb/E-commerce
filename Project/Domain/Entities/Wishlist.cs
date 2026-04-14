namespace Project.Domain.Entities;

/// <summary>
/// Represents a product saved to a user's wishlist for future purchase.
/// A user can only save a given product once (enforced at the DB level).
/// </summary>
public class Wishlist : BaseEntity
{
    // ── Foreign keys ─────────────────────────────────────────────────────────

    /// <summary>FK to the user who saved the product.</summary>
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>FK to the saved product.</summary>
    public int ProductId { get; set; }

    // ── Metadata ──────────────────────────────────────────────────────────────

    /// <summary>UTC timestamp when the product was added to the wishlist.</summary>
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>The user who owns this wishlist entry.</summary>
    public ApplicationUser User { get; set; } = null!;

    /// <summary>The saved product.</summary>
    public Product Product { get; set; } = null!;
}
