using Helpdesk.Base.Domain.AggregationSystem.Interfaces;
using Helpdesk.IdentityAccount.Domain;
using Helpdesk.Permission.Contracts.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Helpdesk.EntityFrameworkCore.DbContext
{
    public abstract class BaseDbContext(DbContextOptions options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<PermissionEntity> Permissions { get; set; }
        public DbSet<PermissionGroup> PermissionGroups { get; set; }
        public DbSet<PermissionGrant> PermissionGrants { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var clrType = entityType.ClrType;

                if (typeof(ISoftDelete).IsAssignableFrom(clrType))
                {
                    var parameter = Expression.Parameter(clrType, "e");
                    var property = Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
                    var condition = Expression.Equal(property, Expression.Constant(false));
                    var filter = Expression.Lambda(condition, parameter);

                    builder.Entity(clrType).HasQueryFilter(filter);
                }
            }
        }
    }
}