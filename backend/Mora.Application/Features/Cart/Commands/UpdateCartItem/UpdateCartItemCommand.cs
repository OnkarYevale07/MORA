using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record UpdateCartItemCommand(long ItemId, int Quantity) : ICommand<CartResponse>;
