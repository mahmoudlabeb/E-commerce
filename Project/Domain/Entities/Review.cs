namespace Project.Domain.Entities;

/// <summary>
/// Represents a customer review for a product (rating + optional comment).
/// A user may submit only one review per product (enforced at the DB level).
/// </summary>
public class Review : BaseEntity
{
    // ── Foreign keys ─────────────────────────────────────────────────────────

    /// <summary>FK to the user who wrote the review.</summary>
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>FK to the reviewed product.</summary>
    public int ProductId { get; set; }

    // ── Content ───────────────────────────────────────────────────────────────

    /// <summary>Star rating between 1 (worst) and 5 (best).</summary>
    [Range(1, 5)]
    public int Rating { get; set; }

    /// <summary>Optional free-text feedback left by the customer.</summary>
    [MaxLength(2000)]
    public string? Comment { get; set; }

    // ── Navigation ────────────────────────────────────────────────────────────

    /// <summary>The user who wrote this review.</summary>
    public ApplicationUser User { get; set; } = null!;

    /// <summary>The product being reviewed.</summary>
    public Product Product { get; set; } = null!;
}
