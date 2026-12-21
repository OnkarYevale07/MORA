using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.Catalog;

public sealed record AdjustVariantStockCommand(
    long ProductId,
    long VariantId,
    int Change,
    string Reason,
    string Notes) : ICommand<InventoryAdjustmentResponse>;
