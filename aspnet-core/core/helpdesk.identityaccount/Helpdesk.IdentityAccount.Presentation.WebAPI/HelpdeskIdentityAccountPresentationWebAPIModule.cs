using Helpdesk.Base.Shared.ModuleManagement;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Presentation")]

namespace Helpdesk.IdentityAccount.Presentation.WebAPI;

internal class HelpdeskIdentityAccountPresentationWebAPIModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        //services.AddRazorPages().AddViewLocalization().AddDataAnnotationsLocalization(options =>
        //{
        //    // type is actualy doesn't matter. because we are using a custom localizer
        //    options.DataAnnotationLocalizerProvider = (type, factory) => factory.Create(typeof(Type));
        //}).AddApplicationPart(typeof(HelpdeskIdentityAccountPresentationWebAPIModule).Assembly);
    }
}
