using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.LocalEventBus.Contracts;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Application")]

namespace Helpdesk.LocalEventBus;

internal class LocalEventBusModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<ILocalEventBus, LocalEventBusPublisher>();
        var types = LocalEventBusHelper.GetTypes();

        foreach (var type in types)
        {
            services.AddTransient(type.GetInterfaces().First(x => x.GetGenericTypeDefinition() == typeof(ILocalEventHandler<>)), type);
        }
    }
}
