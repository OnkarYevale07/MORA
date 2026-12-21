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

namespace Mora.Application.Features.Catalog;

public sealed class AdjustVariantStockCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser,
    ILogger<AdjustVariantStockCommandHandler> logger) : IRequestHandler<AdjustVariantStockCommand, InventoryAdjustmentResponse>
{
    public async Task<InventoryAdjustmentResponse> Handle(AdjustVariantStockCommand request, CancellationToken cancellationToken)
    {
        var product = await db.Products.Include(p => p.Variants).GetByIdAsync(request.ProductId, cancellationToken);
        var variant = product.Variants.FirstOrDefault(v => v.Id == request.VariantId)
            ?? throw new NotFoundException(nameof(ProductVariant), request.VariantId);

        if (!EnumContractMapper.TryParseSnakeEnum<InventoryReason>(request.Reason, out var reason))
            throw new BusinessRuleException($"Invalid inventory adjustment reason '{request.Reason}'.");

        var previousStock = variant.Stock;
        var newStock = Math.Max(0, previousStock + request.Change);
        variant.Stock = newStock;
        product.RecalculateStock();

        var adjustment = new InventoryAdjustment
        {
            ProductId = product.Id,
            ProductName = product.Name,
            VariantId = variant.Id,
            Sku = variant.Sku,
            VariantLabel = variant.Name,
            PreviousStock = previousStock,
            Change = newStock - previousStock,
            NewStock = newStock,
            Reason = reason,
            Notes = request.Notes,
            PerformedBy = currentUser.Email ?? "System"
        };

        db.InventoryAdjustments.Add(adjustment);
        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Adjusted stock for SKU {Sku}: {Prev} -> {Next} ({Reason})",
            variant.Sku, previousStock, newStock, reason);

        return adjustment.ToResponse();
    }
}
