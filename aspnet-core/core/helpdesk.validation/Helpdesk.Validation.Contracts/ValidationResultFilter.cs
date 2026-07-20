using Helpdesk.ExceptionHandling.Contract.ResultPattern;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Helpdesk.Validation.Contracts;

public class ValidationResultFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is BadRequestObjectResult badRequest && badRequest.Value is ValidationProblemDetails validationProblem)
        {
            string message = "";
            foreach (var items in validationProblem.Errors)
            {
                foreach (var item in items.Value)
                {
                    message += "- " + item + "\r\n";
                }
            }

            var result = ResultFactory.FailureSimple(message);

            badRequest.Value = result;
        }

        await next();
    }
}
