using Helpdesk.Base.Shared.ModuleManagement;
using Helpdesk.JsonLocalization.Contract;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Helpdesk.Core.Application")]

namespace Helpdesk.JsonLocalization;

internal class HelpdeskJsonLocalizationModule : HelpdeskModule
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.Configure<RequestLocalizationOptions>(options =>
        {
            var supportedCultures = new[] { new CultureInfo("en"), new CultureInfo("de") };

            options.SupportedCultures = supportedCultures;
            options.SupportedUICultures = supportedCultures;
            options.DefaultRequestCulture = new RequestCulture("en");
            options.RequestCultureProviders.Insert(0,
                new CustomRequestCultureProvider(async context =>
                {
                    string culture = "";

                    if (context.Request.Query.TryGetValue("ReturnUrl", out var returnUrl))
                    {
                        var queryParams = QueryHelpers.ParseQuery(returnUrl);
                        if (queryParams.TryGetValue("culture", out var embeddedCulture))
                            culture = embeddedCulture!;
                    }

                    return new ProviderCultureResult(culture, culture);
                }));
            options.RequestCultureProviders.Insert(1, new QueryStringRequestCultureProvider() { QueryStringKey = "culture", UIQueryStringKey = "culture" });
            options.RequestCultureProviders.Insert(2, new CookieRequestCultureProvider());
            options.RequestCultureProviders.Insert(3, new AcceptLanguageHeaderRequestCultureProvider());
        });

        services.AddSingleton(provider =>
        {
            var service = new JsonLocalizationManager();
            return service;
        });

        services.AddSingleton<IStringLocalizerFactory, JsonStringLocalizerFactory>();
        services.AddScoped<IStringLocalizer, JsonStringLocalizer>();
        services.AddSingleton<IJsonLocalizationManager, JsonLocalizationManager>();
    }
}
