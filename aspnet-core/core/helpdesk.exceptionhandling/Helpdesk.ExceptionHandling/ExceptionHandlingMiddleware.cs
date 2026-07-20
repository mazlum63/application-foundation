using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.Base.Domain.ExceptionHandling.Interfaces;
using Helpdesk.ExceptionHandling.Contract;
using Helpdesk.ExceptionHandling.Contract.Exceptions;
using Helpdesk.JsonLocalization.Contract;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using System.Collections;
using System.Net;
using System.Text.Json;

namespace Helpdesk.ExceptionHandling;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate next;
    private readonly IJsonLocalizationManager localization;

    public ExceptionHandlingMiddleware(RequestDelegate next, IJsonLocalizationManager localization)
    {
        this.next = next;
        this.localization = localization;
    }

    public async Task Invoke(HttpContext httpContext)
    {
        try
        {
            await next(httpContext);
        }
        catch (Exception ex)
        {
            if (httpContext.Response.HasStarted)
            {
                throw;
            }
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        if (exception is AuthorizationException)
        {
            await HandleAuthorizationException(context);
        }

        context.Response.Clear();
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)GetStatusCode(context, exception);

        ResponseInfo result = GetErrorResponseMessage(context, exception);

        await context.Response.WriteAsync(JsonSerializer.Serialize(result, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }

    private static HttpStatusCode GetStatusCode(HttpContext context, Exception exception)
    {
        if (exception is AuthorizationException)
        {
            var authenticated = context.User.Identity!.IsAuthenticated;
            return authenticated ? HttpStatusCode.Forbidden : HttpStatusCode.Unauthorized;
        }
        if (exception is ConcurrencyException)
        {
            return HttpStatusCode.Conflict;
        }
        if (exception is DomainException)
        {
            return HttpStatusCode.Forbidden;
        }

        return HttpStatusCode.InternalServerError;
    }

    private ResponseInfo GetErrorResponseMessage(HttpContext context, Exception exception)
    {
        string culture = "en";
        var language = context.Request.Headers["AcceptLanguage"].ToString();
        if (language != null && language.Length == 2)
            culture = language;

        if (exception is ConcurrencyException)
        {
            return GetConcurrencyResponseInfo(culture);
        }

        var responseInfo = GetDefaultResponseInfo(culture);
        responseInfo.Data = exception.Data;

        if (exception is DomainException domainException)
            responseInfo.Message = GetTextWithData(culture, domainException.Message, domainException.Data);

        if (exception is IHasCode hasErrorCode)
            responseInfo.Code = !string.IsNullOrWhiteSpace(hasErrorCode.Code) ? GetTextWithData(culture, hasErrorCode.Code, exception.Data) : GetDefaultResponseInfo(culture).Code;

        if (exception is IHasDetails hasErrorDetails)
            responseInfo.Details = GetTextWithData(culture, hasErrorDetails.Details, exception.Data);

        return responseInfo;
    }

    private static async Task HandleAuthorizationException(HttpContext context)
    {
        bool authenticated = context.User.Identity?.IsAuthenticated ?? false;
        if (authenticated)
        {
            await context.ForbidAsync();
        }
        else
        {
            await context.ChallengeAsync();
        }
        await Task.CompletedTask;
    }

    private ResponseInfo GetConcurrencyResponseInfo(string culture)
    {
        string text = "HelpdeskGeneral__Exception:Concurrency";
        ResponseInfo info = new()
        {
            Message = localization.GetString(culture, text),
        };

        return info;
    }

    private ResponseInfo GetDefaultResponseInfo(string culture)
    {
        ResponseInfo info = new()
        {
            Code = localization.GetString(culture, GeneralErrorCodes.Default),
        };

        return info;
    }

    private string? GetTextWithData(string culture, string? text, IDictionary data)
    {
        string? localizedString = localization.GetString(culture, text);
        if (localizedString is not null)
        {
            foreach (DictionaryEntry item in data)
            {
                if (item.Value is not null)
                {
                    localizedString = localizedString.Replace($"{{{item.Key}}}", item.Value.ToString());
                }
            }
        }
        return localizedString;
    }
}