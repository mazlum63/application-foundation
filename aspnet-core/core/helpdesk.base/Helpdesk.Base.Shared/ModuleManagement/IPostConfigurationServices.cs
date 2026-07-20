using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Base.Shared.ModuleManagement;

internal interface IPostConfigurationServices
{
    void PostConfigureServices(IServiceCollection services);
}
