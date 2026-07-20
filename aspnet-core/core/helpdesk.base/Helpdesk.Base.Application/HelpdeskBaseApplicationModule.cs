using Helpdesk.Base.Shared.ModuleManagement;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Application")]

namespace Helpdesk.Base.Application;

public class HelpdeskBaseApplicationModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
    }
}
