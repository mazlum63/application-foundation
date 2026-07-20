using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Base.Shared.ModuleManagement;

public abstract class HelpdeskModule : IHelpdeskModule, IPreConfigurationServices, IPostConfigurationServices, IPreAppInitialization, IOnAppInitialization, IPostAppInitialization
{
    public virtual void PreConfigureServices(IServiceCollection services) { }

    public virtual void ConfigureServices(IServiceCollection services) { }

    public virtual void PostConfigureServices(IServiceCollection services) { }

    public virtual void PreAppInitialization(WebApplication app) { }

    public virtual void OnAppInitialization(WebApplication app) { }

    public virtual void PostAppInitialization(WebApplication app) { }
}
