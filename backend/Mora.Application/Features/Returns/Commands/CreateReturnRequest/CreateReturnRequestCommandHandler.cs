using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class CreateReturnRequestCommandHandler(
    IApplicationDbContext db,
    ICurrentUserService currentUser) : IRequestHandler<CreateReturnRequestCommand, ReturnRequestResponse>
{
    public async Task<ReturnRequestResponse> Handle(CreateReturnRequestCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        var order = await db.Orders.AsNoTracking()
            .GetSingleAsync(o => o.OrderNumber == request.OrderNumber, request.OrderNumber, cancellationToken);

        if (order.CustomerId != userId)
            throw new ForbiddenAccessException();

        var ret = new ReturnRequest
        {
            ReturnNumber = $"RET-{DateTime.UtcNow:yyyy}-{Random.Shared.Next(100, 999)}",
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            CustomerId = userId,
            CustomerName = order.CustomerName,
            ItemName = request.ItemName.Trim(),
            Sku = request.Sku.Trim(),
            Quantity = request.Quantity,
            Reason = request.Reason.Trim(),
            Notes = request.Notes?.Trim(),
            RefundAmount = request.RefundAmount,
            Status = ReturnStatus.Requested
        };

        db.ReturnRequests.Add(ret);
        await db.SaveChangesAsync(cancellationToken);
        return ret.ToResponse();
    }
}
