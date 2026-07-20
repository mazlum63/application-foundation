using Helpdesk.Base.Domain.ExceptionHandling;
using System.Net;

namespace Helpdesk.ExceptionHandling.Contract.ResultPattern.ProjectResults;

public class HelpdeskBadRequestResult : Result
{
    public HelpdeskBadRequestResult() : base(false)
    {
        StatusCode = HttpStatusCode.BadRequest;
        ResponseInfo = new ResponseInfo(code: GeneralErrorCodes.InvalidRequest);
    }

    public HelpdeskBadRequestResult(ResponseInfo responseInfo) : base(false)
    {
        StatusCode = HttpStatusCode.BadRequest;
        ResponseInfo = responseInfo;
    }

    public HelpdeskBadRequestResult(string message) : base(false)
    {
        StatusCode = HttpStatusCode.BadRequest;
        ResponseInfo = new ResponseInfo(message);
    }
}