namespace Mora.Application.Features.OrdersAndReturns;

public sealed record OrderAddressModel(
    string Label,
    string FullName,
    string Phone,
    string Line1,
    string? Line2,
    string City,
    string State,
    string PostalCode,
    string Country);

public sealed record OrderItemResponse(
    long ProductId,
    long VariantId,
    string Sku,
    string Name,
    string BrandName,
    string VariantLabel,
    string ImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public sealed record ShipmentEventResponse(
    string Status,
    string Title,
    string Description,
    string? Location,
    DateTime Timestamp);

public sealed record OrderResponse(
    long Id,
    string OrderNumber,
    long CustomerId,
    string CustomerName,
    string CustomerEmail,
    IReadOnlyList<OrderItemResponse> Items,
    OrderAddressModel ShippingAddress,
    string DeliveryMethod,
    string DeliveryEstimate,
    string? TrackingNumber,
    string? Carrier,
    string Status,
    string PaymentMethod,
    string PaymentStatus,
    string? CouponCode,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal ShippingFee,
    decimal TaxAmount,
    decimal Total,
    IReadOnlyList<ShipmentEventResponse> Timeline,
    DateTime CreatedAt,
    DateTime UpdatedAt);
