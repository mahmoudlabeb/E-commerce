namespace Project.Domain.Entities;

/// <summary>
/// Extends ASP.NET Core Identity's IdentityUser with e-commerce profile fields.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>User's first name.</summary>
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>User's last name.</summary>
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    /// <summary>Full shipping / billing address.</summary>
    [MaxLength(500)]
    public string? Address { get; set; }

    // PhoneNumber is already defined on IdentityUser — no need to redeclare.

    /// <summary>Wallet balance used for the Wallet payment method.</summary>
    public decimal WalletBalance { get; set; } = 0m;

    /// <summary>URL / relative path to the user's profile picture.</summary>
    [MaxLength(500)]
    public string? ProfilePicture { get; set; }

    /// <summary>Flag to soft-disable a user account without deleting it.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>UTC timestamp when the account was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Soft-delete flag.</summary>
    public bool IsDeleted { get; set; } = false;

    // ── Navigation properties ────────────────────────────────────────────────

    /// <summary>Refresh tokens issued to this user.</summary>
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];

    /// <summary>Orders placed by this user.</summary>
    public ICollection<Order> Orders { get; set; } = [];

    /// <summary>Reviews written by this user.</summary>
    public ICollection<Review> Reviews { get; set; } = [];

    /// <summary>Wishlist items saved by this user.</summary>
    public ICollection<Wishlist> WishlistItems { get; set; } = [];

    /// <summary>Shopping carts belonging to this user.</summary>
    public ICollection<Cart> Carts { get; set; } = [];
}
