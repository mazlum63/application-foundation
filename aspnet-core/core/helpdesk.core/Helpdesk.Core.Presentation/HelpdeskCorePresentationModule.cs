using Helpdesk.Base.Presentation;
using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.IdentityAccount.Presentation.WebAPI;
using Helpdesk.IdentityAccount.Presentation.WebUI;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Presentation")]

namespace Helpdesk.Core.Presentation;

[HelpdeskDependency([typeof(HelpdeskBasePresentationModule)])]
[HelpdeskDependency([typeof(HelpdeskIdentityAccountPresentationWebAPIModule)])]
[HelpdeskDependency([typeof(HelpdeskIdentityAccountPresentationWebUIModule)])]
internal class HelpdeskCorePresentationModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
    }
}
