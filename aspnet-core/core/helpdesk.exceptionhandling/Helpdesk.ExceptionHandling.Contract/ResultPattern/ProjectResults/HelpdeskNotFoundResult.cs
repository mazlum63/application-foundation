using Helpdesk.Base.Domain.ExceptionHandling;
using System.Net;

namespace Helpdesk.ExceptionHandling.Contract.ResultPattern.ProjectResults;

public class HelpdeskNotFoundResult : Result
{
    public HelpdeskNotFoundResult() : base(false)
    {
        StatusCode = HttpStatusCode.NotFound;
        ResponseInfo = new ResponseInfo(GeneralErrorCodes.NotFound);
    }

    public HelpdeskNotFoundResult(ResponseInfo responseInfo) : base(false)
    {
        StatusCode = HttpStatusCode.NotFound;
        ResponseInfo = responseInfo;
    }

    public HelpdeskNotFoundResult(string message) : base(false)
    {
        StatusCode = HttpStatusCode.NotFound;
        ResponseInfo = new ResponseInfo(message);
    }
}