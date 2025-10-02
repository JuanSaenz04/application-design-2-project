using DTOs.Response.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Filters;

public class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var statusCode = 500;
        var response = new ExceptionFilterResponseDTO()
        {
            ExecutionSuccessful = false,
            Message = "Internal server error"
        };

        context.Result = new ObjectResult(response)
        {
            StatusCode = statusCode
        };
    }
}
