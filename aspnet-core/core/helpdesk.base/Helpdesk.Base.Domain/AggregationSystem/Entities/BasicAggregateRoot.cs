using Helpdesk.Base.Domain.AggregationSystem.Interfaces;

namespace Helpdesk.Base.Domain.AggregationSystem.Entities;

public abstract class BasicAggregateRoot<TKey> : Entity<TKey>, IAggregateRoot<TKey>
{
    protected BasicAggregateRoot()
    {

    }

    protected BasicAggregateRoot(TKey id) : base(id)
    {

    }
}