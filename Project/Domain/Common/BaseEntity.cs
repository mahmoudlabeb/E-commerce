namespace Project.Domain.Common;

/// <summary>
/// Base class for all auditable domain entities.
/// Provides soft-delete support and automatic audit timestamps.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Primary key (auto-increment integer).
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// UTC timestamp when the entity was first created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// UTC timestamp when the entity was last modified. Null if never updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Soft-delete flag. When true, the entity is considered logically deleted
    /// and should be excluded from normal queries via a global query filter.
    /// </summary>
    public bool IsDeleted { get; set; } = false;
}
