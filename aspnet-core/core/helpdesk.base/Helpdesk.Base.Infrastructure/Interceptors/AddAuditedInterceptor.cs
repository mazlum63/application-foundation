using Helpdesk.Base.Domain.AggregationSystem.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Security.Claims;

namespace Helpdesk.Base.Infrastructure.Interceptors
{
    public class AddAuditedInterceptor(IHttpContextAccessor contextAccessor) : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;
            if (context == null)
                return base.SavingChangesAsync(eventData, result, cancellationToken);


            var entityEntries = context.ChangeTracker.Entries<FullAuditedAggregateRoot<Guid>>();

            foreach (var entityEntry in entityEntries)
            {
                switch (entityEntry.State)
                {
                    case EntityState.Added:
                        HandleInsert(entityEntry);
                        break;
                    case EntityState.Modified:
                        HandleEdit(entityEntry);
                        break;
                    case EntityState.Deleted:
                        HandleDelete(entityEntry);
                        entityEntry.State = EntityState.Modified;
                        break;
                }
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
        private void HandleInsert(EntityEntry<FullAuditedAggregateRoot<Guid>> entityEntry)
        {
            entityEntry.Entity.CreatorId = GetCurrentUserId();
            entityEntry.Entity.CreationTime = DateTime.UtcNow;
        }

        private void HandleEdit(EntityEntry<FullAuditedAggregateRoot<Guid>> entityEntry)
        {
            entityEntry.Entity.LastModifierId = GetCurrentUserId();
            entityEntry.Entity.LastModificationTime = DateTime.UtcNow;
            entityEntry.Entity.Version = Guid.NewGuid();
            entityEntry.Entity.ConcurrencyStamp = Guid.NewGuid().ToString("N");
        }

        private void HandleDelete(EntityEntry<FullAuditedAggregateRoot<Guid>> entityEntry)
        {
            if (entityEntry.Entity is not null and FullAuditedAggregateRoot<Guid> && !entityEntry.Entity.IsDeleted)
            {
                entityEntry.Entity.IsDeleted = true;
                entityEntry.Entity.DeleterId = GetCurrentUserId();
                entityEntry.Entity.DeletionTime = DateTime.UtcNow;
            }
        }

        private Guid? GetCurrentUserId()
        {
            var currentUser = contextAccessor.HttpContext!.User;
            var userId = currentUser.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (userId is null)
                return null;

            return Guid.Parse(userId);
        }
    }
}
