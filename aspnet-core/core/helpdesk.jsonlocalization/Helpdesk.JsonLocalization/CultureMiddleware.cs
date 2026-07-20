using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.WebUtilities;
using System.Globalization;

namespace Helpdesk.JsonLocalization;

public class CultureMiddleware
{
    private readonly RequestDelegate _next;

    public CultureMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        string? culture = null;

        string? cultureQuery = context.Request.Query["culture"];
        if (cultureQuery is not null)
        {
            culture = cultureQuery.ToString();
        }

        string? returnUrl = context.Request.Query["ReturnUrl"];
        if (returnUrl is not null)
        {
            var uri = new Uri("http://dummy.com" + returnUrl);
            var queryParams = QueryHelpers.ParseQuery(uri.Query);
            if (queryParams.TryGetValue("culture", out var queryCulture))
            {
                culture = !string.IsNullOrWhiteSpace(queryCulture) ? queryCulture.ToString() : CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
            }
        }

        if (culture is not null)
        {
            context.Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture, culture)),
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
                );

        }

        await _next(context);
    }
}

public static class CultureMiddlewareExtension
{
    public static IApplicationBuilder UseCultureMiddleware(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);

        return app.UseMiddleware<CultureMiddleware>();
    }
}