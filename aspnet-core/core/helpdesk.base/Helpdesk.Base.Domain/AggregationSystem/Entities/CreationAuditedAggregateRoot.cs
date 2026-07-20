using Helpdesk.Base.Domain.AggregationSystem.Interfaces;

namespace Helpdesk.Base.Domain.AggregationSystem.Entities;

public abstract class CreationAuditedAggregateRoot<TKey> : AggregationRoot<TKey>, ICreationAuditedObject
{
    public virtual DateTime CreationTime { get; set; }

    public virtual Guid? CreatorId { get; set; }

    protected CreationAuditedAggregateRoot()
    {

    }

    protected CreationAuditedAggregateRoot(TKey id) : base(id)
    {

    }
}