using Mora.Application.Common.Models;
using Mora.Domain.Entities;

namespace Mora.Application.Features.OrdersAndReturns;

public static class OrderMapperExtensions
{
    public static OrderResponse ToResponse(this Order o) => new(
        o.Id, o.OrderNumber, o.CustomerId, o.CustomerName, o.CustomerEmail,
        o.Items.Select(i => new OrderItemResponse(
            i.ProductId, i.VariantId, i.Sku, i.Name, i.BrandName,
            i.VariantLabel, i.ImageUrl, i.UnitPrice, i.Quantity, i.LineTotal)).ToList(),
        new OrderAddressModel(
            o.ShippingAddress.Label, o.ShippingAddress.FullName, o.ShippingAddress.Phone,
            o.ShippingAddress.Line1, o.ShippingAddress.Line2, o.ShippingAddress.City,
            o.ShippingAddress.State, o.ShippingAddress.PostalCode, o.ShippingAddress.Country),
        o.DeliveryMethod.ToApiString(), o.DeliveryEstimate, o.TrackingNumber, o.Carrier,
        o.Status.ToApiString(), o.PaymentMethod.ToApiString(), o.PaymentStatus.ToApiString(),
        o.CouponCode, o.Subtotal, o.DiscountAmount, o.ShippingFee, o.TaxAmount, o.Total,
        o.Timeline.OrderBy(t => t.TimestampUtc).Select(t => new ShipmentEventResponse(
            t.Status.ToApiString(), t.Title, t.Description, t.Location, t.TimestampUtc)).ToList(),
        o.CreatedAt, o.UpdatedAt ?? o.CreatedAt);

    public static CreateOrderCommand ToCreate(this CreateOrderRequest req) => new(
        req.Items, req.ShippingAddress, req.DeliveryMethod, req.PaymentMethod, req.CouponCode, req.ClearCart);

    public static UpdateOrderStatusCommand ToUpdate(this UpdateOrderStatusRequest req, string orderNumber) =>
        new(orderNumber, req.Status, req.Note, req.TrackingNumber, req.Carrier);

    public static CancelOrderCommand ToCommand(this CancelOrderRequest? req, string orderNumber) =>
        new(orderNumber, req?.Reason);
}
