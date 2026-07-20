using Helpdesk.Base.Domain.AggregationSystem.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Helpdesk.Base.Domain.AggregationSystem.Entities;

public abstract class FullAuditedAggregateRoot<TKey> : AuditedAggregateRoot<TKey>, IFullAuditedObject
{
    public virtual bool IsDeleted { get; set; }
    public virtual Guid? DeleterId { get; set; }
    public virtual DateTime? DeletionTime { get; set; }

    [ConcurrencyCheck]
    public virtual Guid Version { get; set; } = Guid.NewGuid();

    protected FullAuditedAggregateRoot()
    {

    }

    protected FullAuditedAggregateRoot(TKey id) : base(id)
    {

    }
}