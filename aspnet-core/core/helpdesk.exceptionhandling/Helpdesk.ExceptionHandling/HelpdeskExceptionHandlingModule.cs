using Helpdesk.Base.Shared.ModuleManagement;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Application")]

namespace Helpdesk.ExceptionHandling;

internal class HelpdeskExceptionHandlingModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
    }
}
