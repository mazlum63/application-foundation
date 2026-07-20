using Helpdesk.Base.Domain.AggregationSystem.Interfaces;
using Helpdesk.Base.Domain.Repositories.Interfaces;
using Helpdesk.Base.EFCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Helpdesk.Base.Infrastructure.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : class, IEntity
{
    private readonly IApplicationDbContext dbContext;
    private readonly DbSet<TEntity> dbSet;
    public Repository(IApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
        dbSet = this.dbContext.Set<TEntity>();
    }

    public async Task<TEntity> InsertAsync(TEntity entity, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        await dbSet.AddAsync(entity, cancellationToken);

        if (autoSave)
            await dbContext.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task InsertManyAsync(IEnumerable<TEntity> entities, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        foreach (var entity in entities)
            await InsertAsync(entity, false, cancellationToken);

        if (autoSave)
            await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        var query = dbSet.AsNoTracking().AsQueryable();

        return await query.SingleOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<long> CountAsync(CancellationToken cancellationToken = default)
    {
        return await dbSet.LongCountAsync(cancellationToken);
    }

    public async Task<List<TEntity>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await dbSet.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<List<TEntity>> GetPagedListAsync(int skipCount, int takeCount, string sorting, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = dbSet.AsQueryable().AsNoTracking();

        return await query.Skip(skipCount).Take(takeCount).ToListAsync(cancellationToken);
    }
    public async Task<TEntity?> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await dbSet.AsNoTracking().FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = dbSet.AsQueryable().AsNoTracking();
        return await query.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<TEntity> UpdateAsync(TEntity entity, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        dbSet.Update(entity);

        if (autoSave)
            await dbContext.SaveChangesAsync(cancellationToken);

        return entity;
    }

    public async Task UpdateManyAsync(IEnumerable<TEntity> entities, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        foreach (TEntity entity in entities)
            await UpdateAsync(entity, false, cancellationToken);

        if (autoSave)
            await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Expression<Func<TEntity, bool>> predicate, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        TEntity? entity = await dbSet.FirstOrDefaultAsync(predicate, cancellationToken);

        if (entity is not null)
            dbSet.Remove(entity);

        if (autoSave)
            await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(TEntity entity, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        TEntity? result = await dbSet.FirstOrDefaultAsync(e => e == entity, cancellationToken);
        if (result is not null)
            await DeleteAsync(result, autoSave, cancellationToken);
    }

    public async Task DeleteDirectAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        await dbSet.Where(predicate).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task DeleteManyAsync(IEnumerable<TEntity> entities, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        foreach (var entity in entities)
            await DeleteAsync(entity, false, cancellationToken);

        if (autoSave)
            await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default)
    {
        return await dbSet.AnyAsync(predicate, cancellationToken);
    }

    public IQueryable<TEntity> GetQueryable()
    {
        return dbSet.AsQueryable();
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

public class Repository<TEntity, TKey> : Repository<TEntity>, IRepository<TEntity, TKey> where TEntity : class, IEntity<TKey>
{
    private readonly IApplicationDbContext dbContext;
    private readonly DbSet<TEntity> dbSet;
    public Repository(IApplicationDbContext dbContext) : base(dbContext)
    {
        this.dbContext = dbContext;
        dbSet = this.dbContext.Set<TEntity>();
    }

    public async Task<TEntity?> GetAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return await FindAsync(id, cancellationToken);
    }

    public async Task<TEntity?> FindAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return await dbSet.FindAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(TKey id, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        TEntity? entity = await FindAsync(id, cancellationToken);
        if (entity is not null)
            await DeleteAsync(entity, autoSave, cancellationToken);
    }

    public async Task DeleteManyAsync(IEnumerable<TKey> ids, bool autoSave = true, CancellationToken cancellationToken = default)
    {
        foreach (var id in ids)
            await DeleteAsync(id, false, cancellationToken);

        if (autoSave)
            await dbContext.SaveChangesAsync(cancellationToken);
    }
}