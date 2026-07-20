namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IDeletionAuditedObject : IHasDeletionTime
{
    Guid? DeleterId { get; }
}