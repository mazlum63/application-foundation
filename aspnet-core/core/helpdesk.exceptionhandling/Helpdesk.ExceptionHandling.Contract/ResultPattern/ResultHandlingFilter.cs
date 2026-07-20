using Helpdesk.Base.Domain.ExceptionHandling;
using Helpdesk.Base.Domain.ExceptionHandling.Interfaces;
using Helpdesk.JsonLocalization.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections;

namespace Helpdesk.ExceptionHandling.Contract.ResultPattern;

public class ResultHandlingFilter(IJsonLocalizationManager localization) : IAsyncResultFilter
{
    private readonly IJsonLocalizationManager localization = localization;
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        string culture = "en";
        // var language = context.HttpContext.Request.Headers.AcceptLanguage[0];
        var language = context.HttpContext.Request.Headers["Accept-Language"].ToString();
        if (language != null && language.Length == 2)
            culture = language;


        if (context.Result is ObjectResult objectResult)
        {
            if (objectResult.Value is Result result && result.ResponseInfo is not null)
            {
                HandleLocalizeResponseInfo(result.ResponseInfo, culture);
            }
        }
        await next();
    }
    private void HandleLocalizeResponseInfo(ResponseInfo info, string culture)
    {
        if (info is IHasCode hasCode)
        {
            info.Code = GetTextWithData(culture, hasCode.Code, info.Data);
        }
        if (info is IHasMessage hasMessage)
        {
            info.Message = GetTextWithData(culture, hasMessage.Message, info.Data);
        }
        if (info is IHasDetails hasDetails)
        {
            info.Details = GetTextWithData(culture, hasDetails.Details, info.Data);
        }
    }

    private string? GetTextWithData(string culture, string? text, IDictionary? data)
    {
        string? localizedString = localization.GetString(culture, text);
        if (localizedString is not null && data?.Count > 0)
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