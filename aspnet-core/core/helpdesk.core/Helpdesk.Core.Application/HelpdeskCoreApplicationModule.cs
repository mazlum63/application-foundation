using Helpdesk.Base.Application;
using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.Email;
using Helpdesk.ExceptionHandling;
using Helpdesk.IdentityAccount.Application;
using Helpdesk.JsonLocalization;
using Helpdesk.LocalEventBus;
using Helpdesk.Permission;
using Helpdesk.Validation;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Application")]

namespace Helpdesk.Core.Application;

[HelpdeskDependency([typeof(HelpdeskBaseApplicationModule)])]
[HelpdeskDependency([typeof(HelpdeskEmailModule)])]
[HelpdeskDependency([typeof(HelpdeskExceptionHandlingModule)])]
[HelpdeskDependency([typeof(HelpdeskIdentityAccountApplicationModule)])]
[HelpdeskDependency([typeof(HelpdeskJsonLocalizationModule)])]
[HelpdeskDependency([typeof(LocalEventBusModule)])]
[HelpdeskDependency([typeof(HelpdeskPermissionModule)])]
[HelpdeskDependency([typeof(HelpdeskValidationModule)])]
internal class HelpdeskCoreApplicationModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
    }
}
