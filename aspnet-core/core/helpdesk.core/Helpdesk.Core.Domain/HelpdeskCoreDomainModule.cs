using Helpdesk.Base.Domain;
using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.IdentityAccount.Domain;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Domain")]

namespace Helpdesk.Core.Domain;

[HelpdeskDependency([typeof(HelpdeskBaseDomainModule)])]
[HelpdeskDependency([typeof(HelpdeskIdentityAccountDomainModule)])]
internal class HelpdeskCoreDomainModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {

    }
}
