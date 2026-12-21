using Mora.Domain.Enums;

namespace Mora.Application.Common.Models;

/// <summary>
/// Maps domain enums to the snake_case string conventions used by the frontend.
/// </summary>
public static class EnumContractMapper
{
    public static string ToApiString(this UserRole role) => role switch
    {
        UserRole.Customer => "customer",
        UserRole.Support => "support",
        UserRole.CatalogManager => "catalog_manager",
        UserRole.Admin => "admin",
        _ => "customer"
    };

    public static string ToApiString(this UserStatus status) => status switch
    {
        UserStatus.Active => "active",
        UserStatus.Suspended => "suspended",
        _ => "active"
    };

    public static string ToApiString(this ProductStatus status) => status switch
    {
        ProductStatus.Active => "active",
        ProductStatus.Draft => "draft",
        ProductStatus.Archived => "archived",
        _ => "active"
    };

    public static string ToApiString(this OrderStatus status) => status switch
    {
        OrderStatus.Placed => "placed",
        OrderStatus.Confirmed => "confirmed",
        OrderStatus.Processing => "processing",
        OrderStatus.Shipped => "shipped",
        OrderStatus.OutForDelivery => "out_for_delivery",
        OrderStatus.Delivered => "delivered",
        OrderStatus.Cancelled => "cancelled",
        OrderStatus.Returned => "returned",
        OrderStatus.Refunded => "refunded",
        _ => "placed"
    };

    public static string ToApiString(this PaymentMethod method) => method switch
    {
        PaymentMethod.Upi => "upi",
        PaymentMethod.Card => "card",
        PaymentMethod.Netbanking => "netbanking",
        PaymentMethod.Cod => "cod",
        _ => "upi"
    };

    public static string ToApiString(this PaymentStatus status) => status switch
    {
        PaymentStatus.Pending => "pending",
        PaymentStatus.Paid => "paid",
        PaymentStatus.Failed => "failed",
        PaymentStatus.Refunded => "refunded",
        _ => "pending"
    };

    public static string ToApiString(this DeliveryMethod method) => method switch
    {
        DeliveryMethod.Standard => "standard",
        DeliveryMethod.Express => "express",
        _ => "standard"
    };

    public static string ToApiString(this ReturnStatus status) => status switch
    {
        ReturnStatus.Requested => "requested",
        ReturnStatus.Approved => "approved",
        ReturnStatus.PickupScheduled => "pickup_scheduled",
        ReturnStatus.Received => "received",
        ReturnStatus.Refunded => "refunded",
        ReturnStatus.Rejected => "rejected",
        _ => "requested"
    };

    public static string ToApiString(this ReviewStatus status) => status switch
    {
        ReviewStatus.Published => "published",
        ReviewStatus.Pending => "pending",
        ReviewStatus.Flagged => "flagged",
        ReviewStatus.Hidden => "hidden",
        _ => "published"
    };

    public static string ToApiString(this DiscountType type) => type switch
    {
        DiscountType.Percentage => "percentage",
        DiscountType.Fixed => "fixed",
        _ => "percentage"
    };

    public static string ToApiString(this PromotionDiscountType type) => type switch
    {
        PromotionDiscountType.Percentage => "percentage",
        PromotionDiscountType.Fixed => "fixed",
        PromotionDiscountType.FreeShipping => "free_shipping",
        _ => "percentage"
    };

    public static string ToApiString(this InventoryReason reason) => reason switch
    {
        InventoryReason.Restock => "restock",
        InventoryReason.Sale => "sale",
        InventoryReason.Damage => "damage",
        InventoryReason.Audit => "audit",
        InventoryReason.Return => "return",
        _ => "audit"
    };

    public static string ToApiString(this SupportTicketStatus status) => status switch
    {
        SupportTicketStatus.Open => "open",
        SupportTicketStatus.Resolved => "resolved",
        _ => "open"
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
