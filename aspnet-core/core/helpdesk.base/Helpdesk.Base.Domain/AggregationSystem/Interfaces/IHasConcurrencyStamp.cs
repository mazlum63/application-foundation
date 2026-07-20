namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IHasConcurrencyStamp
{
    string ConcurrencyStamp { get; set; }
}