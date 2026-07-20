namespace Helpdesk.LocalEventBus.Contracts;

public interface ILocalEventHandler<in TEvent>
{
    Task HandleEventAsync(TEvent eventData);
}
