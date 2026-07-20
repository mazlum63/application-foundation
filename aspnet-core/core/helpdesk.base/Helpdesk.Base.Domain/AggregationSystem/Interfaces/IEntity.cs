namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IEntity
{

}

public interface IEntity<TKey> : IEntity
{
    TKey Id { get; }
}