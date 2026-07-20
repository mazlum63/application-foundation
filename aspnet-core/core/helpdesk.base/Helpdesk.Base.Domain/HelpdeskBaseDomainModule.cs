using Helpdesk.Base.Shared.ModuleManagement;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Domain")]

namespace Helpdesk.Base.Domain;

public class HelpdeskBaseDomainModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {

    }
}
