namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IHasModificationTime
{
    DateTime? LastModificationTime { get; }
}