using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Entities;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class CreateOrderCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser,
    ILogger<CreateOrderCommandHandler> logger) : IRequestHandler<CreateOrderCommand, OrderResponse>
{
    private const decimal FreeShippingThreshold = 1999m;

    public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        return await db.ExecuteInTransactionAsync(async ct =>
        {
            var userId = currentUser.UserId ?? throw new UnauthorizedException();
            var user = await db.Users.GetByIdAsync(userId, ct);

        if (!EnumContractMapper.TryParseSnakeEnum<DeliveryMethod>(request.DeliveryMethod, out var deliveryMethod))
            deliveryMethod = DeliveryMethod.Standard;
        if (!EnumContractMapper.TryParseSnakeEnum<PaymentMethod>(request.PaymentMethod, out var paymentMethod))
            paymentMethod = PaymentMethod.Upi;

        var variantIds = request.Items.Select(i => i.VariantId).Distinct().ToList();
        var variants = await db.ProductVariants
            .Include(v => v.Product).ThenInclude(p => p.Brand)
            .Where(v => variantIds.Contains(v.Id))
            .ToDictionaryAsync(v => v.Id, cancellationToken);

        var orderItems = new List<OrderItem>();
        decimal subtotal = 0m;
        decimal taxAmount = 0m;

        foreach (var itemInput in request.Items)
        {
            if (!variants.TryGetValue(itemInput.VariantId, out var variant) || variant.ProductId != itemInput.ProductId)
                throw new NotFoundException(nameof(ProductVariant), itemInput.VariantId);

            if (!variant.Active || variant.Stock < itemInput.Quantity)
                throw new BusinessRuleException($"Insufficient stock for '{variant.Product.Name} ({variant.Name})'.");

            var prevStock = variant.Stock;
            variant.Stock -= itemInput.Quantity;
            variant.Product.RecalculateStock();

            var lineTotal = variant.Price * itemInput.Quantity;
            subtotal += lineTotal;
            taxAmount += Math.Round(lineTotal - lineTotal / (1m + variant.Product.TaxRatePercent / 100m), 0, MidpointRounding.AwayFromZero);

            orderItems.Add(new OrderItem
            {
                ProductId = variant.ProductId,
                VariantId = variant.Id,
                Sku = variant.Sku,
                Name = variant.Product.Name,
                BrandName = variant.Product.Brand.Name,
                VariantLabel = variant.Name,
                ImageUrl = variant.ImageUrl ?? variant.Product.Images.FirstOrDefault() ?? string.Empty,
                UnitPrice = variant.Price,
                Quantity = itemInput.Quantity,
                LineTotal = lineTotal
            });

            db.InventoryAdjustments.Add(new InventoryAdjustment
            {
                ProductId = variant.ProductId,
                ProductName = variant.Product.Name,
                VariantId = variant.Id,
                Sku = variant.Sku,
                VariantLabel = variant.Name,
                PreviousStock = prevStock,
                Change = -itemInput.Quantity,
                NewStock = variant.Stock,
                Reason = InventoryReason.Sale,
                Notes = "Stock deducted on order placement",
                PerformedBy = user.Email
            });
        }

        decimal discountAmount = 0m;
        string? appliedCouponCode = null;
        if (!string.IsNullOrWhiteSpace(request.CouponCode))
        {
            var code = request.CouponCode.Trim().ToUpperInvariant();
            var now = DateTime.UtcNow;
            var coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Code == code && c.Active, cancellationToken);
            if (coupon is not null && coupon.ValidUntilUtc >= now && subtotal >= coupon.MinOrderAmount && coupon.UsedCount < coupon.UsageLimit)
            {
                discountAmount = coupon.DiscountType == DiscountType.Percentage
                    ? Math.Round(subtotal * coupon.Value / 100m, 0, MidpointRounding.AwayFromZero)
                    : Math.Min(coupon.Value, subtotal);

                if (coupon.MaxDiscountAmount.HasValue)
                    discountAmount = Math.Min(discountAmount, coupon.MaxDiscountAmount.Value);

                coupon.UsedCount += 1;
                appliedCouponCode = coupon.Code;
            }
        }

        var discountedSubtotal = Math.Max(0m, subtotal - discountAmount);
        var baseShipping = discountedSubtotal >= FreeShippingThreshold ? 0m : 99m;
        var expressFee = deliveryMethod == DeliveryMethod.Express && baseShipping > 0 ? 100m : 0m;
        var shippingFee = baseShipping + expressFee;
        var total = discountedSubtotal + shippingFee;

        var orderNumber = $"MORA-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(1000, 9999)}";
        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerId = user.Id,
            CustomerName = user.FullName,
            CustomerEmail = user.Email,
            ShippingAddress = new OrderAddress
            {
                Label = request.ShippingAddress.Label,
                FullName = request.ShippingAddress.FullName,
                Phone = request.ShippingAddress.Phone,
                Line1 = request.ShippingAddress.Line1,
                Line2 = request.ShippingAddress.Line2,
                City = request.ShippingAddress.City,
                State = request.ShippingAddress.State,
                PostalCode = request.ShippingAddress.PostalCode,
                Country = request.ShippingAddress.Country
            },
            DeliveryMethod = deliveryMethod,
            DeliveryEstimate = deliveryMethod == DeliveryMethod.Express ? "1–2 business days" : "3–5 business days",
            Status = OrderStatus.Placed,
            PaymentMethod = paymentMethod,
            PaymentStatus = paymentMethod == PaymentMethod.Cod ? PaymentStatus.Pending : PaymentStatus.Paid,
            CouponCode = appliedCouponCode,
            Subtotal = subtotal,
            DiscountAmount = discountAmount,
            ShippingFee = shippingFee,
            TaxAmount = taxAmount,
            Total = total,
            Items = orderItems,
            Timeline =
            [
                new ShipmentEvent
                {
                    Status = OrderStatus.Placed,
                    Title = "Order Placed",
                    Description = "Order received and awaiting confirmation.",
                    TimestampUtc = DateTime.UtcNow
                }
            ]
        };

        db.Orders.Add(order);

        if (request.ClearCart)
        {
            var cartItems = await db.CartItems.Where(c => c.UserId == userId).ToListAsync(ct);
            db.CartItems.RemoveRange(cartItems);
        }

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new BusinessRuleException("Inventory or coupon availability changed while placing your order. Please try again.");
        }

        logger.LogInformation("Order {OrderNumber} placed by {UserId} for ₹{Total}", order.OrderNumber, user.Id, order.Total);

        return order.ToResponse();
        }, cancellationToken);
    }
}
