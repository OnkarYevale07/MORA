namespace Mora.Domain.Enums;

public enum OrderStatus
{
    Unknown = 0,
    Placed = 1,
    Confirmed = 2,
    Processing = 3,
    Shipped = 4,
    OutForDelivery = 5,
    Delivered = 6,
    Cancelled = 7,
    Returned = 8,
    Refunded = 9
}
