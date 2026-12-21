using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record RemoveWishlistCommand(long ProductId) : ICommand;
