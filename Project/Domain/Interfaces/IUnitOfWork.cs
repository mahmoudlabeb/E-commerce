namespace Project.Domain.Interfaces;

/// <summary>
/// Unit of Work contract — coordinates a single database transaction
/// across multiple repositories, ensuring all changes are committed atomically.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    // ── Repositories ───────────────────────────────────────────────────────────
    IGenericRepository<Category>     Categories     { get; }
    IGenericRepository<Product>      Products       { get; }
    IGenericRepository<ProductImage> ProductImages  { get; }
    IGenericRepository<PromoCode>    PromoCodes     { get; }
    IGenericRepository<Cart>         Carts          { get; }
    IGenericRepository<CartItem>     CartItems      { get; }
    IGenericRepository<Order>        Orders         { get; }
    IGenericRepository<OrderItem>    OrderItems     { get; }
    IGenericRepository<Review>       Reviews        { get; }
    IGenericRepository<Wishlist>     Wishlists      { get; }
    IGenericRepository<RefreshToken> RefreshTokens  { get; }

    // ── Persistence ────────────────────────────────────────────────────────────
    Task<int> CompleteAsync();
    IGenericRepository<T> Repository<T>() where T : class;

    // ── Transactions ──────────────────────────────────────────────────────────
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
