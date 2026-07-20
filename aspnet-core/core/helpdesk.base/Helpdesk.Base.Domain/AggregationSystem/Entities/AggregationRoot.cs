using Helpdesk.Base.Domain.AggregationSystem.Interfaces;

namespace Helpdesk.Base.Domain.AggregationSystem.Entities;

public abstract class AggregationRoot<TKey> : BasicAggregateRoot<TKey>, IHasConcurrencyStamp
{
    public virtual string ConcurrencyStamp { get; set; } = Guid.NewGuid().ToString("N");

    protected AggregationRoot()
    {

    }

    protected AggregationRoot(TKey id) : base(id)
    {

    }
}