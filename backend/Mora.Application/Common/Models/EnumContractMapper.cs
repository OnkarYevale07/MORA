using Mora.Domain.Enums;

namespace Mora.Application.Common.Models;

/// <summary>
/// Maps domain enums to Capitalized PascalCase string contracts used across API and frontend.
/// </summary>
public static class EnumContractMapper
{
    public static string ToApiString(this UserRole role) => role switch
    {
        UserRole.Customer => nameof(UserRole.Customer),
        UserRole.Support => nameof(UserRole.Support),
        UserRole.CatalogManager => nameof(UserRole.CatalogManager),
        UserRole.Admin => nameof(UserRole.Admin),
        _ => nameof(UserRole.Customer)
    };

    public static string ToApiString(this UserStatus status) => status switch
    {
        UserStatus.Active => nameof(UserStatus.Active),
        UserStatus.Suspended => nameof(UserStatus.Suspended),
        _ => nameof(UserStatus.Active)
    };

    public static string ToApiString(this ProductStatus status) => status switch
    {
        ProductStatus.Active => nameof(ProductStatus.Active),
        ProductStatus.Draft => nameof(ProductStatus.Draft),
        ProductStatus.Archived => nameof(ProductStatus.Archived),
        _ => nameof(ProductStatus.Active)
    };

    public static string ToApiString(this OrderStatus status) => status switch
    {
        OrderStatus.Placed => nameof(OrderStatus.Placed),
        OrderStatus.Confirmed => nameof(OrderStatus.Confirmed),
        OrderStatus.Processing => nameof(OrderStatus.Processing),
        OrderStatus.Shipped => nameof(OrderStatus.Shipped),
        OrderStatus.OutForDelivery => nameof(OrderStatus.OutForDelivery),
        OrderStatus.Delivered => nameof(OrderStatus.Delivered),
        OrderStatus.Cancelled => nameof(OrderStatus.Cancelled),
        OrderStatus.Returned => nameof(OrderStatus.Returned),
        OrderStatus.Refunded => nameof(OrderStatus.Refunded),
        _ => nameof(OrderStatus.Placed)
    };

    public static string ToApiString(this PaymentMethod method) => method switch
    {
        PaymentMethod.Upi => nameof(PaymentMethod.Upi),
        PaymentMethod.Card => nameof(PaymentMethod.Card),
        PaymentMethod.Netbanking => nameof(PaymentMethod.Netbanking),
        PaymentMethod.Cod => nameof(PaymentMethod.Cod),
        _ => nameof(PaymentMethod.Upi)
    };

    public static string ToApiString(this PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => nameof(PaymentStatus.Pending),
        PaymentStatus.Paid => nameof(PaymentStatus.Paid),
        PaymentStatus.Failed => nameof(PaymentStatus.Failed),
        PaymentStatus.Refunded => nameof(PaymentStatus.Refunded),
        _ => nameof(PaymentStatus.Pending)
    };

    public static string ToApiString(this DeliveryMethod method) => method switch
    {
        DeliveryMethod.Standard => nameof(DeliveryMethod.Standard),
        DeliveryMethod.Express => nameof(DeliveryMethod.Express),
        _ => nameof(DeliveryMethod.Standard)
    };

    public static string ToApiString(this ReturnStatus status) => status switch
    {
        ReturnStatus.Requested => nameof(ReturnStatus.Requested),
        ReturnStatus.Approved => nameof(ReturnStatus.Approved),
        ReturnStatus.PickupScheduled => nameof(ReturnStatus.PickupScheduled),
        ReturnStatus.Received => nameof(ReturnStatus.Received),
        ReturnStatus.Refunded => nameof(ReturnStatus.Refunded),
        ReturnStatus.Rejected => nameof(ReturnStatus.Rejected),
        _ => nameof(ReturnStatus.Requested)
    };

    public static string ToApiString(this ReviewStatus status) => status switch
    {
        ReviewStatus.Published => nameof(ReviewStatus.Published),
        ReviewStatus.Pending => nameof(ReviewStatus.Pending),
        ReviewStatus.Flagged => nameof(ReviewStatus.Flagged),
        ReviewStatus.Hidden => nameof(ReviewStatus.Hidden),
        _ => nameof(ReviewStatus.Published)
    };

    public static string ToApiString(this DiscountType type) => type switch
    {
        DiscountType.Percentage => nameof(DiscountType.Percentage),
        DiscountType.Fixed => nameof(DiscountType.Fixed),
        _ => nameof(DiscountType.Percentage)
    };

    public static string ToApiString(this PromotionDiscountType type) => type switch
    {
        PromotionDiscountType.Percentage => nameof(PromotionDiscountType.Percentage),
        PromotionDiscountType.Fixed => nameof(PromotionDiscountType.Fixed),
        PromotionDiscountType.FreeShipping => nameof(PromotionDiscountType.FreeShipping),
        _ => nameof(PromotionDiscountType.Percentage)
    };

    public static string ToApiString(this InventoryReason reason) => reason switch
    {
        InventoryReason.Restock => nameof(InventoryReason.Restock),
        InventoryReason.Sale => nameof(InventoryReason.Sale),
        InventoryReason.Damage => nameof(InventoryReason.Damage),
        InventoryReason.Audit => nameof(InventoryReason.Audit),
        InventoryReason.Return => nameof(InventoryReason.Return),
        _ => nameof(InventoryReason.Audit)
    };

    public static string ToApiString(this SupportTicketStatus status) => status switch
    {
        SupportTicketStatus.Open => nameof(SupportTicketStatus.Open),
        SupportTicketStatus.Resolved => nameof(SupportTicketStatus.Resolved),
        _ => nameof(SupportTicketStatus.Open)
    };

    public static bool TryParseSnakeEnum<TEnum>(string? value, out TEnum result) where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            result = default;
            return false;
        }

        var normalized = value.Replace("_", string.Empty, StringComparison.Ordinal);
        if (Enum.TryParse(normalized, ignoreCase: true, out result) &&
            !string.Equals(normalized, "Unknown", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        result = default;
        return false;
    }
}
