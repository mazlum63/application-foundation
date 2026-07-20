using Helpdesk.LocalEventBus.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.LocalEventBus;

public class LocalEventBusPublisher(IServiceProvider sp) : ILocalEventBus
{
    public Task PublishAsync<TEvent>(TEvent eventData) where TEvent : class
    {
        return Task.WhenAll(
            sp.GetRequiredService<IEnumerable<ILocalEventHandler<TEvent>>>()
            .Select(x => x.HandleEventAsync(eventData))
            );
    }
}