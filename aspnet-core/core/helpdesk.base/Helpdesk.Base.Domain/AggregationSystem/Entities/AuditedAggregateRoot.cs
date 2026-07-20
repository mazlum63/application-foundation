using Helpdesk.Base.Domain.AggregationSystem.Interfaces;

namespace Helpdesk.Base.Domain.AggregationSystem.Entities;

public abstract class AuditedAggregateRoot<TKey> : CreationAuditedAggregateRoot<TKey>, IAuditedObject
{
    public virtual Guid? LastModifierId { get; set; }

    public virtual DateTime? LastModificationTime { get; set; }

    protected AuditedAggregateRoot()
    {

    }


    protected AuditedAggregateRoot(TKey id) : base(id)
    {

    }
}