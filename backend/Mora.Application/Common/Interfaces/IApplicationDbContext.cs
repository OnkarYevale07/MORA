using Microsoft.EntityFrameworkCore;
using Mora.Domain.Entities;

namespace Mora.Application.Common.Interfaces;

/// <summary>
/// Abstraction for the application's EF Core database context.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Address> Addresses { get; }
    DbSet<RoleDefinition> RoleDefinitions { get; }

    DbSet<Category> Categories { get; }
    DbSet<Brand> Brands { get; }
    DbSet<Product> Products { get; }
    DbSet<ProductVariant> ProductVariants { get; }
    DbSet<InventoryAdjustment> InventoryAdjustments { get; }

    DbSet<CartItem> CartItems { get; }
    DbSet<WishlistItem> WishlistItems { get; }
    DbSet<Coupon> Coupons { get; }
    DbSet<Promotion> Promotions { get; }

    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<ShipmentEvent> ShipmentEvents { get; }
    DbSet<ReturnRequest> ReturnRequests { get; }

    DbSet<Review> Reviews { get; }
    DbSet<ShippingZone> ShippingZones { get; }
    DbSet<TaxRule> TaxRules { get; }
    DbSet<HomepageContent> HomepageContents { get; }
    DbSet<SupportTicket> SupportTickets { get; }

    DbSet<TEntity> Set<TEntity>() where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default);
}
