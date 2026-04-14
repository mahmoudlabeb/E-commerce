namespace Project.Domain.Entities;

/// <summary>
/// Represents a product listed for sale by a seller.
/// </summary>
public class Product : BaseEntity
{
    /// <summary>Product display name.</summary>
    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Detailed product description.</summary>
    [MaxLength(5000)]
    public string? Description { get; set; }

    /// <summary>Sale price per unit.</summary>
    public decimal Price { get; set; }

    /// <summary>Current available stock quantity.</summary>
    public int StockQuantity { get; set; }

    /// <summary>Whether the product is publicly visible and purchasable.</summary>
    public bool IsActive { get; set; } = true;

    // ── Foreign keys ─────────────────────────────────────────────────────────

    /// <summary>FK to the seller (ApplicationUser).</summary>
    [MaxLength(450)]
    public string SellerId { get; set; } = string.Empty;

    /// <summary>FK to the category this product belongs to.</summary>
    public int CategoryId { get; set; }

    // ── Navigation properties ─────────────────────────────────────────────────

    /// <summary>The seller of this product.</summary>
    public ApplicationUser Seller { get; set; } = null!;

    /// <summary>The category this product belongs to.</summary>
    public Category Category { get; set; } = null!;

    /// <summary>Product images (one marked as main/thumbnail).</summary>
    public ICollection<ProductImage> Images { get; set; } = [];

    /// <summary>Cart items referencing this product.</summary>
    public ICollection<CartItem> CartItems { get; set; } = [];

    /// <summary>Order items referencing this product.</summary>
    public ICollection<OrderItem> OrderItems { get; set; } = [];

    /// <summary>Customer reviews for this product.</summary>
    public ICollection<Review> Reviews { get; set; } = [];

    /// <summary>Wishlist entries for this product.</summary>
    public ICollection<Wishlist> WishlistItems { get; set; } = [];
}
