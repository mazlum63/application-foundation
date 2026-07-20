namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface ISoftDelete
{
    bool IsDeleted { get; }
}