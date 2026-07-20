using Helpdesk.Base.Shared.ModuleManagement;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Presentation")]

namespace Helpdesk.Base.Presentation;

public class HelpdeskBasePresentationModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
    }
}
