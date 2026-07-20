using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.IdentityAccount.Application.EmailManagement;
using Helpdesk.IdentityAccount.Application.ProfileManagement;
using Helpdesk.IdentityAccount.Application.RoleManagement;
using Helpdesk.IdentityAccount.Application.UserManagement;
using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.IdentityAccount.Infrastructure;

public class HelpdeskIdentityAccountInfrastructureModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<IEmailAppService, EmailAppService>();
        services.AddScoped<IUserAppService, UserAppService>();
        services.AddScoped<IProfileAppService, ProfileAppService>();
        services.AddScoped<IAuthenticatorAppService, AuthenticatorAppService>();
        services.AddScoped<IRoleApptService, RoleAppService>();
    }
}