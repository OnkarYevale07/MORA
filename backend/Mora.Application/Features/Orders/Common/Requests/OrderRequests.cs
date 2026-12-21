namespace Mora.Application.Features.OrdersAndReturns;

public sealed record CreateOrderItemRequest(long ProductId, long VariantId, int Quantity);

public sealed record CreateOrderRequest(
    List<CreateOrderItemRequest> Items,
    OrderAddressModel ShippingAddress,
    string DeliveryMethod,
    string PaymentMethod,
    string? CouponCode,
    bool ClearCart = true);

public sealed record UpdateOrderStatusRequest(string Status, string? Note, string? TrackingNumber, string? Carrier);
public sealed record CancelOrderRequest(string? Reason);
