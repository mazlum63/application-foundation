using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Base.EFCore;

public interface IApplicationDbContext
{
    DbSet<TEntity> Set<TEntity>() where TEntity : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
