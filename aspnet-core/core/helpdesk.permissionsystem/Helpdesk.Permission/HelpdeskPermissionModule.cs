using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.Permission.Contracts;
using Helpdesk.Permission.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Application")]

namespace Helpdesk.Permission;

internal class HelpdeskPermissionModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<PermissionManager>();
        services.AddScoped<IPermissionAppService, PermissionAppService>();
        services.AddScoped<IPermissionChecker, PermissionAppService>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
    }
}
