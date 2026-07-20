namespace Helpdesk.Base.Domain.AggregationSystem.Interfaces;

public interface IAggregateRoot : IEntity
{
}

public interface IAggregateRoot<TKey> : IEntity<TKey>, IAggregateRoot
{
}