using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record AddToCartCommand(long ProductId, long VariantId, int Quantity = 1) : ICommand<CartResponse>;
