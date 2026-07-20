using System.Linq.Expressions;

namespace Helpdesk.Base.Domain.Repositories.Interfaces;

public interface IChecker<TEntity>
{
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
}