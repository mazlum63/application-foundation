using System.Net;

namespace Helpdesk.Base.Domain.ExceptionHandling;

public class Result
{
    public bool IsSuccess { get; set; }
    public bool IsFailure => !IsSuccess;
    public HttpStatusCode? StatusCode { get; set; } = null;

    public ResponseInfo? ResponseInfo { get; set; } = null;

    public Result(bool isSuccess, HttpStatusCode? statusCode = null, ResponseInfo? responseInfo = null)
    {
        IsSuccess = isSuccess;
        StatusCode = statusCode;
        ResponseInfo = responseInfo;
    }
}

public class Result<TValue> : Result
{
    public TValue Value { get; set; }

    public Result(
        TValue value,
        bool isSuccess,
        HttpStatusCode? statusCode = null,
        ResponseInfo? responseInfo = null
        ) : base(isSuccess, statusCode, responseInfo)
    {
        Value = value;
    }
}