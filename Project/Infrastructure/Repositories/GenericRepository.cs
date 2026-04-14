using Project.Domain.Interfaces;
using Project.Infrastructure.Data;

namespace Project.Infrastructure.Repositories;

/// <summary>
/// Concrete implementation of <see cref="IGenericRepository{T}"/> backed by
/// Entity Framework Core. All write operations are tracked by the EF
/// change-tracker and must be flushed via <see cref="IUnitOfWork.CompleteAsync"/>.
/// </summary>
/// <typeparam name="T">Entity type (must be a reference type).</typeparam>
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    // ── Fields ────────────────────────────────────────────────────────────────

    /// <summary>The shared EF Core database context (scoped lifetime).</summary>
    protected readonly ApplicationDbContext _context;

    /// <summary>Typed DbSet for <typeparamref name="T"/>.</summary>
    protected readonly DbSet<T> _dbSet;

    // ── Constructor ───────────────────────────────────────────────────────────

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet   = context.Set<T>();
    }

    // ── Queries ───────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task<T?> GetByIdAsync(int id)
        => await _dbSet.FindAsync(id);

    /// <inheritdoc/>
    public async Task<T?> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.FirstOrDefaultAsync(predicate);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<T>> GetAllAsync()
        => await _dbSet.AsNoTracking().ToListAsync();

    /// <inheritdoc/>
    public async Task<IReadOnlyList<T>> FindAllAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync();

    /// <inheritdoc/>
    public IQueryable<T> GetQueryable()
        => _dbSet.AsQueryable();

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.AnyAsync(predicate);

    /// <inheritdoc/>
    public async Task<int> CountAsync()
        => await _dbSet.CountAsync();

    /// <inheritdoc/>
    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.CountAsync(predicate);

    // ── Commands ──────────────────────────────────────────────────────────────

    /// <inheritdoc/>
    public async Task AddAsync(T entity)
        => await _dbSet.AddAsync(entity);

    /// <inheritdoc/>
    public async Task AddRangeAsync(IEnumerable<T> entities)
        => await _dbSet.AddRangeAsync(entities);

    /// <inheritdoc/>
    public void Update(T entity)
        => _dbSet.Update(entity);

    /// <inheritdoc/>
    public void Delete(T entity)
        => _dbSet.Remove(entity);

    /// <inheritdoc/>
    public void DeleteRange(IEnumerable<T> entities)
        => _dbSet.RemoveRange(entities);
}
