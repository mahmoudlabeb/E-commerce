namespace Project.Domain.Interfaces;

/// <summary>
/// Generic repository contract that defines all async data-access operations
/// for any entity type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">
/// An entity type. Must be a reference type (class).
/// </typeparam>
public interface IGenericRepository<T> where T : class
{
    // ── Queries ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Retrieves an entity by its integer primary key.
    /// Returns <c>null</c> when not found.
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// Returns the first entity matching the given predicate,
    /// or <c>null</c> when no match is found.
    /// </summary>
    Task<T?> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Returns all entities (respecting any global query filters such as IsDeleted).
    /// </summary>
    Task<IReadOnlyList<T>> GetAllAsync();

    /// <summary>
    /// Returns all entities matching the given predicate.
    /// </summary>
    Task<IReadOnlyList<T>> FindAllAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Returns a queryable for advanced composition (ordering, pagination, includes).
    /// Should remain as <c>IQueryable</c> — do NOT call <c>.ToList()</c> inside the repository.
    /// </summary>
    IQueryable<T> GetQueryable();

    /// <summary>
    /// Checks whether any entity matches the given predicate.
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Returns the total count of entities (respecting global filters).
    /// </summary>
    Task<int> CountAsync();

    /// <summary>
    /// Returns the count of entities matching the predicate.
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>> predicate);

    // ── Commands ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Adds a new entity to the change-tracker (does NOT persist until
    /// <see cref="IUnitOfWork.CompleteAsync"/> is called).
    /// </summary>
    Task AddAsync(T entity);

    /// <summary>
    /// Adds multiple entities to the change-tracker in a single batch.
    /// </summary>
    Task AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// Marks an entity as Modified in the change-tracker.
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Marks an entity as Deleted in the change-tracker (hard delete).
    /// Prefer soft-delete for auditable entities.
    /// </summary>
    void Delete(T entity);

    /// <summary>
    /// Marks multiple entities as Deleted.
    /// </summary>
    void DeleteRange(IEnumerable<T> entities);
}
