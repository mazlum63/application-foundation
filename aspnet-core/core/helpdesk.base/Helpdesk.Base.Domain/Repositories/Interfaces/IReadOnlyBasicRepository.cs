using Helpdesk.Base.Domain.AggregationSystem.Interfaces;

namespace Helpdesk.Base.Domain.Repositories.Interfaces;

public interface IReadOnlyBasicRepository<TEntity> where TEntity : class, IEntity
{
    Task<List<TEntity>> GetListAsync(CancellationToken cancellationToken = default);

    Task<long> CountAsync(CancellationToken cancellationToken = default);

    Task<List<TEntity>> GetPagedListAsync(
        int skipCount,
        int takeCount,
        string sorting,
        CancellationToken cancellationToken = default);
}

public interface IReadOnlyBasicRepository<TEntity, TKey> : IReadOnlyBasicRepository<TEntity> where TEntity : class, IEntity<TKey>
{
    Task<TEntity?> GetAsync(TKey id, CancellationToken cancellationToken = default);

    Task<TEntity?> FindAsync(TKey id, CancellationToken cancellationToken = default);
}