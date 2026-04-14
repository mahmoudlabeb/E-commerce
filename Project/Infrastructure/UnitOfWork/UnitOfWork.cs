using Microsoft.EntityFrameworkCore.Storage;
using Project.Domain.Interfaces;
using Project.Infrastructure.Data;
using Project.Infrastructure.Repositories;

namespace Project.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    private IGenericRepository<Category>?     _categories;
    private IGenericRepository<Product>?      _products;
    private IGenericRepository<ProductImage>? _productImages;
    private IGenericRepository<PromoCode>?    _promoCodes;
    private IGenericRepository<Cart>?         _carts;
    private IGenericRepository<CartItem>?     _cartItems;
    private IGenericRepository<Order>?        _orders;
    private IGenericRepository<OrderItem>?    _orderItems;
    private IGenericRepository<Review>?       _reviews;
    private IGenericRepository<Wishlist>?     _wishlists;
    private IGenericRepository<RefreshToken>? _refreshTokens;

    private readonly Dictionary<Type, object> _repositories = [];

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Category> Categories => _categories ??= new GenericRepository<Category>(_context);
    public IGenericRepository<Product> Products => _products ??= new GenericRepository<Product>(_context);
    public IGenericRepository<ProductImage> ProductImages => _productImages ??= new GenericRepository<ProductImage>(_context);
    public IGenericRepository<PromoCode> PromoCodes => _promoCodes ??= new GenericRepository<PromoCode>(_context);
    public IGenericRepository<Cart> Carts => _carts ??= new GenericRepository<Cart>(_context);
    public IGenericRepository<CartItem> CartItems => _cartItems ??= new GenericRepository<CartItem>(_context);
    public IGenericRepository<Order> Orders => _orders ??= new GenericRepository<Order>(_context);
    public IGenericRepository<OrderItem> OrderItems => _orderItems ??= new GenericRepository<OrderItem>(_context);
    public IGenericRepository<Review> Reviews => _reviews ??= new GenericRepository<Review>(_context);
    public IGenericRepository<Wishlist> Wishlists => _wishlists ??= new GenericRepository<Wishlist>(_context);
    public IGenericRepository<RefreshToken> RefreshTokens => _refreshTokens ??= new GenericRepository<RefreshToken>(_context);

    public IGenericRepository<T> Repository<T>() where T : class
    {
        var type = typeof(T);
        if (!_repositories.TryGetValue(type, out var repo))
        {
            repo = new GenericRepository<T>(_context);
            _repositories[type] = repo;
        }
        return (IGenericRepository<T>)repo;
    }

    public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
