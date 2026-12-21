using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed record CreateOrderCommand(
    List<CreateOrderItemRequest> Items,
    OrderAddressModel ShippingAddress,
    string DeliveryMethod,
    string PaymentMethod,
    string? CouponCode,
    bool ClearCart = true) : ICommand<OrderResponse>;
