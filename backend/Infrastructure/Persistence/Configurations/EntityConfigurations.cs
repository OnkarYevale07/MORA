using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mora.Domain.Entities;

namespace Mora.Infrastructure.Persistence.Configurations;

internal static class JsonConversionHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static ValueComparer<List<T>> CreateListComparer<T>() =>
        new(
            (c1, c2) => JsonSerializer.Serialize(c1, JsonOptions) == JsonSerializer.Serialize(c2, JsonOptions),
            c => c == null ? 0 : JsonSerializer.Serialize(c, JsonOptions).GetHashCode(),
            c => JsonSerializer.Deserialize<List<T>>(JsonSerializer.Serialize(c, JsonOptions), JsonOptions) ?? new List<T>());

    public static void ConfigureJsonList<T>(this PropertyBuilder<List<T>> builder)
    {
        builder.HasConversion(
            v => JsonSerializer.Serialize(v, JsonOptions),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<T>()
                : JsonSerializer.Deserialize<List<T>>(v, JsonOptions) ?? new List<T>());
        builder.Metadata.SetValueComparer(CreateListComparer<T>());
    }
}

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.HasIndex(u => new { u.Role, u.Status });
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(32);
        builder.Property(u => u.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(u => u.FullName).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
        builder.Property(u => u.Phone).HasMaxLength(32).IsRequired();
        builder.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
        builder.Property(u => u.AvatarInitials).HasMaxLength(8).IsRequired();

        builder.HasMany(u => u.Addresses).WithOne(a => a.User).HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(u => u.RefreshTokens).WithOne(t => t.User).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(u => u.Orders).WithOne(o => o.Customer).HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(t => t.Id);
        builder.HasIndex(t => t.Token).IsUnique();
        builder.HasIndex(t => t.UserId);
        builder.HasIndex(t => t.ExpiresAtUtc);
        builder.Property(t => t.Token).HasMaxLength(256).IsRequired();
        builder.Property(t => t.ReplacedByToken).HasMaxLength(256);
        builder.Property(t => t.CreatedByIp).HasMaxLength(64);
    }
}

public sealed class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.HasKey(a => a.Id);
        builder.HasIndex(a => new { a.UserId, a.IsDefault });
        builder.Property(a => a.Label).HasMaxLength(64).IsRequired();
        builder.Property(a => a.FullName).HasMaxLength(150).IsRequired();
        builder.Property(a => a.Phone).HasMaxLength(32).IsRequired();
        builder.Property(a => a.Line1).HasMaxLength(256).IsRequired();
        builder.Property(a => a.Line2).HasMaxLength(256);
        builder.Property(a => a.City).HasMaxLength(100).IsRequired();
        builder.Property(a => a.State).HasMaxLength(100).IsRequired();
        builder.Property(a => a.PostalCode).HasMaxLength(20).IsRequired();
        builder.Property(a => a.Country).HasMaxLength(100).IsRequired();
    }
}

public sealed class RoleDefinitionConfiguration : IEntityTypeConfiguration<RoleDefinition>
{
    public void Configure(EntityTypeBuilder<RoleDefinition> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => r.Role).IsUnique();
        builder.Property(r => r.Role).HasConversion<string>().HasMaxLength(32);
        builder.Property(r => r.Name).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(500).IsRequired();
        builder.Property(r => r.Permissions).ConfigureJsonList();
    }
}

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => c.Slug).IsUnique();
        builder.HasIndex(c => c.ParentId);
        builder.HasIndex(c => c.Featured);
        builder.Property(c => c.Name).HasMaxLength(120).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(140).IsRequired();
        builder.Property(c => c.Icon).HasMaxLength(64);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.ImageUrl).HasMaxLength(500);
        builder.HasOne(c => c.Parent).WithMany().HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.HasKey(b => b.Id);
        builder.HasIndex(b => b.Slug).IsUnique();
        builder.HasIndex(b => b.Active);
        builder.Property(b => b.Name).HasMaxLength(120).IsRequired();
        builder.Property(b => b.Slug).HasMaxLength(140).IsRequired();
        builder.Property(b => b.Description).HasMaxLength(500);
        builder.Property(b => b.Country).HasMaxLength(100);
    }
}

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Products_Price_NonNegative", "\"Price\" >= 0");
            t.HasCheckConstraint("CK_Products_Stock_NonNegative", "\"Stock\" >= 0");
        });
        builder.HasKey(p => p.Id);
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => p.Sku).IsUnique();
        builder.HasIndex(p => p.CategoryId);
        builder.HasIndex(p => p.BrandId);
        builder.HasIndex(p => new { p.Status, p.Featured, p.ReviewCount });
        builder.HasIndex(p => new { p.Status, p.CategoryId, p.Price });
        builder.HasIndex(p => new { p.Status, p.CreatedAt });
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(220).IsRequired();
        builder.Property(p => p.Sku).HasMaxLength(64).IsRequired();
        builder.Property(p => p.ShortDescription).HasMaxLength(500);
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.OriginalPrice).HasPrecision(18, 2);
        builder.Property(p => p.TaxRatePercent).HasPrecision(5, 2);
        builder.Property(p => p.Images).ConfigureJsonList();
        builder.Property(p => p.Tags).ConfigureJsonList();
        builder.Property(p => p.Specifications).ConfigureJsonList();

        builder.HasOne(p => p.Brand).WithMany(b => b.Products).HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Variants).WithOne(v => v.Product).HasForeignKey(v => v.ProductId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_ProductVariants_Stock_NonNegative", "\"Stock\" >= 0");
            t.HasCheckConstraint("CK_ProductVariants_Price_NonNegative", "\"Price\" >= 0");
        });
        builder.HasKey(v => v.Id);
        builder.HasIndex(v => v.Sku).IsUnique();
        builder.HasIndex(v => new { v.ProductId, v.Active });
        builder.Property(v => v.ConcurrencyStamp).IsConcurrencyToken();
        builder.Property(v => v.Sku).HasMaxLength(64).IsRequired();
        builder.Property(v => v.Name).HasMaxLength(150).IsRequired();
        builder.Property(v => v.Price).HasPrecision(18, 2);
        builder.Property(v => v.OriginalPrice).HasPrecision(18, 2);
        builder.Property(v => v.Images).ConfigureJsonList();
    }
}

public sealed class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => new { c.UserId, c.ProductId, c.VariantId }).IsUnique();
        builder.HasOne(c => c.User).WithMany(u => u.CartItems).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(c => c.Product).WithMany().HasForeignKey(c => c.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(c => c.Variant).WithMany().HasForeignKey(c => c.VariantId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
{
    public void Configure(EntityTypeBuilder<WishlistItem> builder)
    {
        builder.HasKey(w => w.Id);
        builder.HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();
        builder.HasOne(w => w.User).WithMany(u => u.WishlistItems).HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(w => w.Product).WithMany().HasForeignKey(w => w.ProductId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Coupons_UsedCount_NonNegative", "\"UsedCount\" >= 0");
            t.HasCheckConstraint("CK_Coupons_UsedCount_Lte_UsageLimit", "\"UsedCount\" <= \"UsageLimit\"");
        });
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => c.Code).IsUnique();
        builder.HasIndex(c => new { c.Active, c.ValidUntilUtc });
        builder.Property(c => c.ConcurrencyStamp).IsConcurrencyToken();
        builder.Property(c => c.DiscountType).HasConversion<string>().HasMaxLength(32);
        builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Value).HasPrecision(18, 2);
        builder.Property(c => c.MinOrderAmount).HasPrecision(18, 2);
        builder.Property(c => c.MaxDiscountAmount).HasPrecision(18, 2);
    }
}

public sealed class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.HasKey(p => p.Id);
        builder.HasIndex(p => new { p.Active, p.StartsAtUtc, p.EndsAtUtc });
        builder.Property(p => p.DiscountType).HasConversion<string>().HasMaxLength(32);
        builder.Property(p => p.Name).HasMaxLength(150).IsRequired();
        builder.Property(p => p.Value).HasPrecision(18, 2);
        builder.Property(p => p.MinSpend).HasPrecision(18, 2);
    }
}

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Orders_Total_NonNegative", "\"Total\" >= 0");
        });
        builder.HasKey(o => o.Id);
        builder.HasIndex(o => o.OrderNumber).IsUnique();
        builder.HasIndex(o => new { o.CustomerId, o.CreatedAt });
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.CreatedAt);
        builder.Property(o => o.DeliveryMethod).HasConversion<string>().HasMaxLength(32);
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(o => o.PaymentMethod).HasConversion<string>().HasMaxLength(32);
        builder.Property(o => o.PaymentStatus).HasConversion<string>().HasMaxLength(32);
        builder.Property(o => o.OrderNumber).HasMaxLength(40).IsRequired();
        builder.Property(o => o.Subtotal).HasPrecision(18, 2);
        builder.Property(o => o.DiscountAmount).HasPrecision(18, 2);
        builder.Property(o => o.ShippingFee).HasPrecision(18, 2);
        builder.Property(o => o.TaxAmount).HasPrecision(18, 2);
        builder.Property(o => o.Total).HasPrecision(18, 2);
        builder.OwnsOne(o => o.ShippingAddress, sa =>
        {
            sa.Property(p => p.Label).HasMaxLength(64);
            sa.Property(p => p.FullName).HasMaxLength(150);
            sa.Property(p => p.Phone).HasMaxLength(32);
            sa.Property(p => p.Line1).HasMaxLength(256);
            sa.Property(p => p.Line2).HasMaxLength(256);
            sa.Property(p => p.City).HasMaxLength(100);
            sa.Property(p => p.State).HasMaxLength(100);
            sa.Property(p => p.PostalCode).HasMaxLength(20);
            sa.Property(p => p.Country).HasMaxLength(100);
        });
        builder.HasMany(o => o.Items).WithOne(i => i.Order).HasForeignKey(i => i.OrderId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(o => o.Timeline).WithOne(t => t.Order).HasForeignKey(t => t.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "\"Quantity\" > 0");
            t.HasCheckConstraint("CK_OrderItems_UnitPrice_NonNegative", "\"UnitPrice\" >= 0");
            t.HasCheckConstraint("CK_OrderItems_LineTotal_NonNegative", "\"LineTotal\" >= 0");
        });
        builder.HasKey(i => i.Id);
        builder.HasIndex(i => i.OrderId);
        builder.HasIndex(i => i.ProductId);
        builder.HasIndex(i => i.VariantId);
        builder.Property(i => i.Sku).HasMaxLength(64).IsRequired();
        builder.Property(i => i.Name).HasMaxLength(200).IsRequired();
        builder.Property(i => i.BrandName).HasMaxLength(120);
        builder.Property(i => i.VariantLabel).HasMaxLength(150);
        builder.Property(i => i.UnitPrice).HasPrecision(18, 2);
        builder.Property(i => i.LineTotal).HasPrecision(18, 2);
        builder.HasOne<Product>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ProductVariant>().WithMany().HasForeignKey(i => i.VariantId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
{
    public void Configure(EntityTypeBuilder<ReturnRequest> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => r.ReturnNumber).IsUnique();
        builder.HasIndex(r => r.OrderId);
        builder.HasIndex(r => new { r.CustomerId, r.CreatedAt });
        builder.HasIndex(r => r.Status);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(r => r.ReturnNumber).HasMaxLength(40).IsRequired();
        builder.Property(r => r.RefundAmount).HasPrecision(18, 2);
        builder.HasOne(r => r.Order).WithMany().HasForeignKey(r => r.OrderId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);
        builder.HasIndex(r => new { r.ProductId, r.Status, r.CreatedAt });
        builder.HasIndex(r => r.CustomerId);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(32);
        builder.HasOne(r => r.Product).WithMany(p => p.Reviews).HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(r => r.Customer).WithMany(u => u.Reviews).HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ShippingZoneConfiguration : IEntityTypeConfiguration<ShippingZone>
{
    public void Configure(EntityTypeBuilder<ShippingZone> builder)
    {
        builder.HasKey(z => z.Id);
        builder.Property(z => z.StandardRate).HasPrecision(18, 2);
        builder.Property(z => z.ExpressRate).HasPrecision(18, 2);
        builder.Property(z => z.FreeShippingThreshold).HasPrecision(18, 2);
    }
}

public sealed class TaxRuleConfiguration : IEntityTypeConfiguration<TaxRule>
{
    public void Configure(EntityTypeBuilder<TaxRule> builder)
    {
        builder.HasKey(t => t.Id);
        builder.HasIndex(t => new { t.HsnCode, t.Active });
        builder.Property(t => t.RatePercent).HasPrecision(5, 2);
    }
}

public sealed class InventoryAdjustmentConfiguration : IEntityTypeConfiguration<InventoryAdjustment>
{
    public void Configure(EntityTypeBuilder<InventoryAdjustment> builder)
    {
        builder.HasKey(a => a.Id);
        builder.HasIndex(a => new { a.ProductId, a.VariantId, a.CreatedAt });
        builder.HasIndex(a => a.CreatedAt);
        builder.Property(a => a.Reason).HasConversion<string>().HasMaxLength(32);
        builder.Property(a => a.Sku).HasMaxLength(64).IsRequired();
        builder.Property(a => a.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(a => a.VariantLabel).HasMaxLength(150);
        builder.Property(a => a.Notes).HasMaxLength(500);
        builder.Property(a => a.PerformedBy).HasMaxLength(256);
        builder.HasOne<Product>().WithMany().HasForeignKey(a => a.ProductId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<ProductVariant>().WithMany().HasForeignKey(a => a.VariantId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ShipmentEventConfiguration : IEntityTypeConfiguration<ShipmentEvent>
{
    public void Configure(EntityTypeBuilder<ShipmentEvent> builder)
    {
        builder.HasKey(s => s.Id);
        builder.HasIndex(s => new { s.OrderId, s.TimestampUtc });
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(s => s.Title).HasMaxLength(150).IsRequired();
        builder.Property(s => s.Description).HasMaxLength(500);
        builder.Property(s => s.Location).HasMaxLength(150);
    }
}

public sealed class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> builder)
    {
        builder.HasKey(t => t.Id);
        builder.HasIndex(t => new { t.Status, t.CreatedAt });
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(t => t.Email).HasMaxLength(256).IsRequired();
        builder.Property(t => t.Subject).HasMaxLength(200).IsRequired();
    }
}

public sealed class HomepageContentConfiguration : IEntityTypeConfiguration<HomepageContent>
{
    public void Configure(EntityTypeBuilder<HomepageContent> builder)
    {
        builder.HasKey(h => h.Id);
        builder.Property(h => h.HeroTitle).HasMaxLength(200);
        builder.Property(h => h.HeroCtaLabel).HasMaxLength(64);
        builder.Property(h => h.HeroCtaLink).HasMaxLength(256);
    }
}
