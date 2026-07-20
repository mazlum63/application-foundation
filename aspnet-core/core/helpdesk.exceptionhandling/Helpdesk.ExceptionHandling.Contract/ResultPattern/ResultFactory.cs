using Helpdesk.Base.Domain.ExceptionHandling;
using System.Net;

namespace Helpdesk.ExceptionHandling.Contract.ResultPattern;

public static class ResultFactory
{
    public static Result SuccessSimple(string message)
    {
        var responseInfo = new ResponseInfo(message);
        return new(true, HttpStatusCode.OK, responseInfo);
    }

    public static Result Success(ResponseInfo? responseInfo = null, HttpStatusCode? statusCode = HttpStatusCode.OK)
    {
        return new(true, statusCode, responseInfo);
    }

    public static Result<TValue> Success<TValue>(TValue value, ResponseInfo? responseInfo = null, HttpStatusCode? statusCode = HttpStatusCode.OK)
    {
        return new(value, true, statusCode, responseInfo);
    }

    public static Result FailureSimple(string message)
    {
        var responseInfo = new ResponseInfo(message);
        return new(false, HttpStatusCode.BadRequest, responseInfo);
    }

    public static Result<TValue> FailureSimple<TValue>(string message)
    {
        var responseInfo = new ResponseInfo(message);
        return new(default, false, HttpStatusCode.BadRequest, responseInfo);
    }

    public static Result Failure(ResponseInfo? responseInfo = null, HttpStatusCode? statusCode = null)
    {
        return new(false, statusCode, responseInfo);
    }

    public static Result<TValue> Failure<TValue>(ResponseInfo? responseInfo = null, HttpStatusCode? statusCode = null)
    {
        return new(default, false, statusCode, responseInfo);
    }
}
