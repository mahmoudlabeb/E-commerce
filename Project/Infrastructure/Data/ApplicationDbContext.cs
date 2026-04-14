using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Project.Infrastructure.Data.Configurations;

namespace Project.Infrastructure.Data;

/// <summary>
/// The main EF Core database context.
/// Inherits from <see cref="IdentityDbContext{TUser}"/> to include
/// all ASP.NET Core Identity tables automatically.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    // ── Constructor ──────────────────────────────────────────────────────────

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // ── DbSets ───────────────────────────────────────────────────────────────

    public DbSet<RefreshToken>  RefreshTokens  { get; set; }
    public DbSet<Category>      Categories     { get; set; }
    public DbSet<Product>       Products       { get; set; }
    public DbSet<ProductImage>  ProductImages  { get; set; }
    public DbSet<PromoCode>     PromoCodes     { get; set; }
    public DbSet<Cart>          Carts          { get; set; }
    public DbSet<CartItem>      CartItems      { get; set; }
    public DbSet<Order>         Orders         { get; set; }
    public DbSet<OrderItem>     OrderItems     { get; set; }
    public DbSet<Review>        Reviews        { get; set; }
    public DbSet<Wishlist>      Wishlists      { get; set; }

    // ── Model configuration ───────────────────────────────────────────────────

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Must call base first so Identity tables are configured correctly.
        base.OnModelCreating(builder);

        // Apply all IEntityTypeConfiguration classes from this assembly.
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // ── Global query filters (soft delete) ───────────────────────────────
        // All entities that inherit BaseEntity are automatically excluded
        // from queries when IsDeleted == true.
        builder.Entity<Category>()    .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Product>()     .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<ProductImage>().HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<PromoCode>()   .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Cart>()        .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<CartItem>()    .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Order>()       .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<OrderItem>()   .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Review>()      .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<Wishlist>()    .HasQueryFilter(e => !e.IsDeleted);
        builder.Entity<ApplicationUser>().HasQueryFilter(e => !e.IsDeleted);
    }

    // ── SaveChanges override — auto-stamp UpdatedAt ───────────────────────────

    /// <summary>
    /// Intercepts saves to automatically set <see cref="BaseEntity.UpdatedAt"/>
    /// on any modified entity before persisting to the database.
    /// </summary>
    public override int SaveChanges()
    {
        StampUpdateTimestamps();
        return base.SaveChanges();
    }

    /// <inheritdoc/>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampUpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void StampUpdateTimestamps()
    {
        var modifiedEntries = ChangeTracker.Entries<BaseEntity>()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in modifiedEntries)
            entry.Entity.UpdatedAt = DateTime.UtcNow;
    }
}
