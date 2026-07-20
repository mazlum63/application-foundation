using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.Email.Contract;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Application")]

namespace Helpdesk.Email;

internal class HelpdeskEmailModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddTransient<IEmailSenderService, EmailSenderService>();
    }
}
