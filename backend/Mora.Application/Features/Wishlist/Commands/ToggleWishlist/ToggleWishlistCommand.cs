using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record ToggleWishlistCommand(long ProductId) : ICommand<bool>;
