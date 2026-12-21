using Mora.Domain.Common;
using Mora.Domain.Enums;

namespace Mora.Domain.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public User Customer { get; set; } = null!;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public OrderAddress ShippingAddress { get; set; } = new();
    public DeliveryMethod DeliveryMethod { get; set; } = DeliveryMethod.Standard;
    public string DeliveryEstimate { get; set; } = "3–5 business days";
    public string? TrackingNumber { get; set; }
    public string? Carrier { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public PaymentMethod PaymentMethod { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
    public string? CouponCode { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal Total { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];
    public ICollection<ShipmentEvent> Timeline { get; set; } = [];
}
