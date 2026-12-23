using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Exceptions;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Entities;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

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

        if (order.Status != OrderStatus.Delivered)
            throw new BusinessRuleException("Only delivered orders are eligible for return.");

        var existingReturn = await db.ReturnRequests.AsNoTracking()
            .FirstOrDefaultAsync(r => r.OrderId == order.Id && r.Status != ReturnStatus.Rejected, cancellationToken);
        if (existingReturn is not null)
            throw new BusinessRuleException($"A return request ({existingReturn.ReturnNumber}) has already been submitted for this order.");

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
