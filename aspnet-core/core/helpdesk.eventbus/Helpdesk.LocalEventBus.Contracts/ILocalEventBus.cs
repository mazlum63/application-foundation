namespace Helpdesk.LocalEventBus.Contracts
{
    public interface ILocalEventBus
    {
        Task PublishAsync<TEvent>(TEvent eventData)
        where TEvent : class;
    }
}
