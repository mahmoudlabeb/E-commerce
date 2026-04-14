namespace Project.Domain.Entities;

/// <summary>
/// Stores JWT refresh tokens for a user to enable silent token renewal.
/// </summary>
public class RefreshToken
{
    public int Id { get; set; }

    /// <summary>Opaque, cryptographically random token string.</summary>
    [MaxLength(500)]
    public string Token { get; set; } = string.Empty;

    /// <summary>UTC datetime when this token expires.</summary>
    public DateTime ExpiresOn { get; set; }

    /// <summary>UTC datetime when this token was created.</summary>
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// UTC datetime when this token was revoked (logout / rotation).
    /// Null means the token is still active.
    /// </summary>
    public DateTime? RevokedOn { get; set; }

    // ── Computed helpers ─────────────────────────────────────────────────────

    /// <summary>True when the token has not expired and has not been revoked.</summary>
    public bool IsActive => RevokedOn is null && DateTime.UtcNow <= ExpiresOn;

    // ── Foreign key ──────────────────────────────────────────────────────────

    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    // ── Navigation ───────────────────────────────────────────────────────────

    public ApplicationUser User { get; set; } = null!;
}
