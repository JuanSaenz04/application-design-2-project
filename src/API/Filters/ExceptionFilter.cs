using DTOs.Response.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Services.Exceptions;

namespace API.Filters;

public class ExceptionFilter(ILogger<ExceptionFilter> logger) : IExceptionFilter
{
    private readonly ILogger<ExceptionFilter>? _logger = logger;

    public void OnException(ExceptionContext context)
    {
        var statusCode = 500;
        var response = new ExceptionFilterResponseDTO()
        {
            ExecutionSuccessful = false,
            Message = "Internal server error"
        };

        if (context.Exception is INotFoundException)
        {
            statusCode = 404;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is IConflictException)
        {
            statusCode = 409;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is AuthenticationException)
        {
            statusCode = 401;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is AuthorizationException)
        {
            statusCode = 403;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is AttractionAccessDeniedException)
        {
            statusCode = 403;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is InvalidStrategyNameException)
        {
            statusCode = 400;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is InvalidRoleException)
        {
            statusCode = 400;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is MissingBirthDateException)
        {
            statusCode = 400;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is InvalidMaintenanceDateException)
        {
            statusCode = 400;
            response.Message = context.Exception.Message;
        }

        if (context.Exception is InvalidMembershipLevelException)
        {
            statusCode = 400;
            response.Message = context.Exception.Message;
        }

        if (statusCode == 500 && _logger is not null)
        {
            _logger.LogError(context.Exception, "An unhandled exception occurred.");
        }

        context.Result = new ObjectResult(response)
        {
            StatusCode = statusCode
        };
    }
}
