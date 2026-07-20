using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Base.Shared.ModuleManagement;

internal interface IPreConfigurationServices
{
    void PreConfigureServices(IServiceCollection services);
}
