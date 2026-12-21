using Mora.Application.Common.CQRS;
using Mora.Application.Features.Catalog;

namespace Mora.Application.Features.AdminAndStore;

public sealed record GetInventoryAdjustmentsQuery : IQuery<IReadOnlyList<InventoryAdjustmentResponse>>;
