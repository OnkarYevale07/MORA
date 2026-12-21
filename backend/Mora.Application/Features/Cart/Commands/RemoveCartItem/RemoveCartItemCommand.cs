using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record RemoveCartItemCommand(long ItemId) : ICommand<CartResponse>;
