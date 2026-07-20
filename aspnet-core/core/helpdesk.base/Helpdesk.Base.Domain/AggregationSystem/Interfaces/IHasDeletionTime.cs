namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IHasDeletionTime : ISoftDelete
{
    DateTime? DeletionTime { get; }
}