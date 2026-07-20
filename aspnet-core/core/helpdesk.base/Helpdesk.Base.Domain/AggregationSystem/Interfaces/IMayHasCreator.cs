namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IMayHasCreator
{
    Guid? CreatorId { get; }
}