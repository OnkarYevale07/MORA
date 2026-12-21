using MediatR;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.CQRS;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;
using Mora.Domain.Common;

namespace Mora.Application.Common.Queries;

public interface IExecutableQuery<TResponse> : IQuery<TResponse>
{
    Task<TResponse> ExecuteAsync(IApplicationDbContext db, CancellationToken cancellationToken);
}

public sealed class ExecutableQueryHandler<TRequest, TResponse>(IApplicationDbContext db)
    : IRequestHandler<TRequest, TResponse>
    where TRequest : IExecutableQuery<TResponse>
{
    public Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken)
        => request.ExecuteAsync(db, cancellationToken);
}

/// <summary>
/// Generic reusable query to fetch any <see cref="BaseEntity"/> by ID and map it to <typeparamref name="TResponse"/>.
/// </summary>
public sealed record GetByIdQuery<TEntity, TResponse>(
    long Id,
    Func<TEntity, TResponse> Mapper,
    Func<IQueryable<TEntity>, IQueryable<TEntity>>? ConfigureQuery = null)
    : IExecutableQuery<TResponse> where TEntity : BaseEntity
{
    public async Task<TResponse> ExecuteAsync(IApplicationDbContext db, CancellationToken cancellationToken)
    {
        IQueryable<TEntity> query = db.Set<TEntity>().AsNoTracking();
        if (ConfigureQuery is not null)
            query = ConfigureQuery(query);

        var entity = await query.GetByIdAsync(Id, cancellationToken);
        return Mapper(entity);
    }
}
