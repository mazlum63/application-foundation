namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IModificationAuditedObject : IHasModificationTime
{
    Guid? LastModifierId { get; }
}