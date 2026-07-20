using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Base.Shared.ModuleManagement;

public interface IHelpdeskModule
{
    void ConfigureServices(IServiceCollection services);
}
