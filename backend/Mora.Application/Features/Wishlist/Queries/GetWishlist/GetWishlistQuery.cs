using Mora.Application.Common.CQRS;
using Mora.Application.Features.Catalog;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record GetWishlistQuery : IQuery<IReadOnlyList<ProductResponse>>;
