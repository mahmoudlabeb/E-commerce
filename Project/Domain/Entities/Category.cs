namespace Project.Domain.Entities;

/// <summary>
/// Represents a product category that supports infinite nesting
/// via a self-referencing parent/child relationship.
/// </summary>
public class Category : BaseEntity
{
    /// <summary>Display name of the category. Must be unique.</summary>
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional description shown on the category page.</summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>URL / path to the category banner image.</summary>
    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    // ── Self-referencing hierarchy ────────────────────────────────────────────

    /// <summary>
    /// FK to the parent category. Null means this is a top-level (root) category.
    /// </summary>
    public int? ParentCategoryId { get; set; }

    /// <summary>Navigation to the parent category.</summary>
    public Category? ParentCategory { get; set; }

    /// <summary>All direct child categories.</summary>
    public ICollection<Category> SubCategories { get; set; } = [];

    // ── Related entities ─────────────────────────────────────────────────────

    /// <summary>Products belonging to this category.</summary>
    public ICollection<Product> Products { get; set; } = [];
}
