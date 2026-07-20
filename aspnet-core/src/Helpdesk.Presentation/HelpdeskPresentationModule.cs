using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.Core.Presentation;
using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Presentation;

[HelpdeskDependency([typeof(HelpdeskCorePresentationModule)])]
public class HelpdeskPresentationModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {

    }
}
