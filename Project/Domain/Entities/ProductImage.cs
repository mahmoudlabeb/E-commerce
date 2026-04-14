namespace Project.Domain.Entities;

/// <summary>
/// Stores one or more images for a product.
/// Exactly one image per product should have <see cref="IsMain"/> = true.
/// </summary>
public class ProductImage : BaseEntity
{
    /// <summary>FK to the owning product.</summary>
    public int ProductId { get; set; }

    /// <summary>URL / relative path to the image file.</summary>
    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// True when this image is the primary thumbnail shown in listings.
    /// </summary>
    public bool IsMain { get; set; } = false;

    // ── Navigation ───────────────────────────────────────────────────────────

    /// <summary>The product this image belongs to.</summary>
    public Product Product { get; set; } = null!;
}
