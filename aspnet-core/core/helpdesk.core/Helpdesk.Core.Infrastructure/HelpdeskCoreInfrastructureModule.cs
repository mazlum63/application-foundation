using Helpdesk.Base.Infrastructure;
using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.IdentityAccount.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("Helpdesk.Infrastructure")]
namespace Helpdesk.Core.Infrastructure;

[HelpdeskDependency([typeof(HelpdeskBaseInfrastructureModule)])]
[HelpdeskDependency([typeof(HelpdeskIdentityAccountInfrastructureModule)])]
internal class HelpdeskCoreInfrastructureModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {

    }
}
