using Mora.Application.Common.CQRS;

namespace Mora.Application.Features.CartAndWishlist;

public sealed record ValidateCouponCommand(string Code, decimal Subtotal) : ICommand<CouponValidationResponse>;
