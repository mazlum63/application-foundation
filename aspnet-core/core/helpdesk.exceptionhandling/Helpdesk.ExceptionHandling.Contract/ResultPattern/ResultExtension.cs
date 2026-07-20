using Helpdesk.Base.Domain.ExceptionHandling;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Helpdesk.ExceptionHandling.Contract.ResultPattern;

public static class ResultExtension
{
    public static TOut Match<TOut>(this Result result, Func<TOut> onSuccess, Func<TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess() : onFailure();
    }

    public static TOut Match<TOut>(this Result result, Func<Result, TOut> onSuccess, Func<Result, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess(result) : onFailure(result);
    }

    public static TOut MatchResponseInfo<TOut>(this Result result, Func<ResponseInfo?, TOut> onSuccess, Func<ResponseInfo?, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess(result.ResponseInfo) : onFailure(result.ResponseInfo);
    }

    public static TOut MatchValue<TValue, TOut>(this Result<TValue> result, Func<TValue?, TOut> onSuccess, Func<TValue?, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Value);
    }

    public static IActionResult ToIActionResult(this Result result)
    {
        int code = (int?)result.StatusCode ?? 0;
        if (result.IsSuccess)
        {
            if (code < 200 || code > 299 || result.StatusCode is null)
                return new OkObjectResult(result) { StatusCode = (int)HttpStatusCode.OK };

            return new OkObjectResult(result) { StatusCode = (int)result.StatusCode };
        }
        else
        {
            return HandleFailure(result, code);
        }
    }
    public static ActionResult<Result> ToActionResult(this Result result)
    {
        int code = (int?)result.StatusCode ?? 0;
        if (result.IsSuccess)
        {
            return new ActionResult<Result>(result);
        }
        else
        {
            return HandleFailure(result, code);
        }
    }
    public static ActionResult<Result<TValue>> ToActionResult<TValue>(this Result<TValue> result)
    {
        int code = (int?)result.StatusCode ?? 0;
        if (result.IsSuccess)
        {
            return new ActionResult<Result<TValue>>(result);
        }
        else
        {
            return HandleFailure(result, code);
        }
    }

    private static ObjectResult HandleFailure(Result result, int code)
    {
        if (code < 400 || result.StatusCode is null)
            return new ObjectResult(result) { StatusCode = (int)HttpStatusCode.BadRequest };

        return new ObjectResult(result) { StatusCode = (int)result.StatusCode };
    }
}