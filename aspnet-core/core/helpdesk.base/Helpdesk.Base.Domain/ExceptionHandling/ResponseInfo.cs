using Helpdesk.Base.Domain.ExceptionHandling.Interfaces;
using System.Collections;

namespace Helpdesk.Base.Domain.ExceptionHandling;

public class ResponseInfo : IHasCode, IHasMessage, IHasDetails
{
    public string? Code { get; set; }

    public string? Message { get; set; }

    public string? Details { get; set; }

    public IDictionary Data { get; set; }

    public ResponseInfo(string? code = null, string? message = null, string? details = null)
    {
        Code = code;
        Message = message;
        Details = details;
        Data = new Dictionary<string, object>();
    }

    public ResponseInfo WithData(string name, object value)
    {
        Data ??= new Dictionary<string, object>();
        Data[name] = value;
        return this;
    }

    public ResponseInfo(string message)
    {
        Code = null;
        Message = message;
        Details = null;
        Data = new Dictionary<string, object>();
    }
}
