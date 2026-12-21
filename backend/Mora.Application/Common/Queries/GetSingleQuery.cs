using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Mora.Application.Common.Extensions;
using Mora.Application.Common.Interfaces;

namespace Mora.Application.Common.Queries;

/// <summary>
/// Generic reusable query to fetch a single entity matching a predicate and map it to <typeparamref name="TResponse"/>.
/// </summary>
public sealed record GetSingleQuery<TEntity, TResponse>(
    Expression<Func<TEntity, bool>> Predicate,
    Func<TEntity, TResponse> Mapper,
    string? ResourceKey = null,
    Func<IQueryable<TEntity>, IQueryable<TEntity>>? ConfigureQuery = null)
    : IExecutableQuery<TResponse> where TEntity : class
{
    public async Task<TResponse> ExecuteAsync(IApplicationDbContext db, CancellationToken cancellationToken)
    {
        IQueryable<TEntity> query = db.Set<TEntity>().AsNoTracking();
        if (ConfigureQuery is not null)
            query = ConfigureQuery(query);

        var entity = await query.GetSingleAsync(Predicate, ResourceKey, cancellationToken);
        return Mapper(entity);
    }
}
