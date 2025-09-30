using Services.Exceptions;

namespace API.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, message) = MapException(ex);
            context.Response.StatusCode = statusCode;

            var result = new
            {
                error = message,
                status = statusCode
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(ex, "An unexpected error occurred.");
            }

            await context.Response.WriteAsJsonAsync(result);
        }
    }

    private (int StatusCode, string ErrorMessage) MapException(Exception ex)
    {
        return ex switch
        {
            INotFoundException => (StatusCodes.Status404NotFound, ex.Message),
            IConflictException => (StatusCodes.Status409Conflict, ex.Message),
            AuthenticationException => (StatusCodes.Status401Unauthorized, ex.Message),
            AuthorizationException => (StatusCodes.Status403Forbidden, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
        };
    }
}
