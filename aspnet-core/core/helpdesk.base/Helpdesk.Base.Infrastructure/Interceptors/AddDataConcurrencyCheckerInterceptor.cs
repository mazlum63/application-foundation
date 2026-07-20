using Helpdesk.Base.Domain.AggregationSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Helpdesk.Base.Infrastructure.Interceptors
{
    public class AddDataConcurrencyCheckerInterceptor : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null)
                return await base.SavingChangesAsync(eventData, result, cancellationToken);

            var entityEntries = context.ChangeTracker.Entries<AggregationRoot<Guid>>();

            foreach (var entityEntry in entityEntries)
            {
                if (entityEntry.State != EntityState.Modified)
                    break;

                var entityType = entityEntry.Entity.GetType();

                var dbSetProperty = context.GetType().GetProperties()
                    .FirstOrDefault(p => p.PropertyType.IsGenericType &&
                                         p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>) &&
                                         p.PropertyType.GetGenericArguments()[0] == entityType);

                if (dbSetProperty != null)
                {
                    var dbSet = dbSetProperty.GetValue(context);

                    await Task.Delay(10000); // for test

                    var entityFromDb = await ((IQueryable<AggregationRoot<Guid>>)dbSet)
                        .AsNoTracking()
                        .FirstOrDefaultAsync(e => e.Id == entityEntry.Entity.Id) ?? throw new InvalidOperationException();

                    if (entityEntry.State == EntityState.Modified && entityFromDb.ConcurrencyStamp != entityEntry.Entity.ConcurrencyStamp)
                    {
                        throw new DbUpdateConcurrencyException("Entity you are working on has been modified.");
                    }
                }
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
