using Helpdesk.Base.Domain.AggregationSystem.Interfaces;

namespace Helpdesk.Base.Domain.AggregationSystem.Entities;

public abstract class Entity<TKey> : IEntity<TKey>
{
    public virtual TKey Id { get; set; }

    protected Entity()
    {

    }

    protected Entity(TKey id)
    {
        Id = id;
    }
}