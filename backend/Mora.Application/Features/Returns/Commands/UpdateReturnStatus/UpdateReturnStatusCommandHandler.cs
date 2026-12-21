using MediatR;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Application.Common.Models;
using Mora.Domain.Enums;
using Mora.Domain.Exceptions;

namespace Mora.Application.Features.OrdersAndReturns;

public sealed class UpdateReturnStatusCommandHandler(IApplicationDbContext db)
    : IRequestHandler<UpdateReturnStatusCommand, ReturnRequestResponse>
{
    public async Task<ReturnRequestResponse> Handle(UpdateReturnStatusCommand request, CancellationToken cancellationToken)
    {
        if (!EnumContractMapper.TryParseSnakeEnum<ReturnStatus>(request.Status, out var status))
            throw new BusinessRuleException($"Invalid return status '{request.Status}'.");

        var ret = await db.ReturnRequests.GetByIdAsync(request.ReturnId, cancellationToken);
        ret.Status = status;
        await db.SaveChangesAsync(cancellationToken);
        return ret.ToResponse();
    }
}
