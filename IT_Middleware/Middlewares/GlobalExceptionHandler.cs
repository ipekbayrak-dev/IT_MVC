using Microsoft.AspNetCore.Diagnostics;

namespace IT_Middleware.Middlewares
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, $"An unhandled exception occurred: {exception.Message}");
            
            var (statusCode, title) = exception switch
            {
                ArgumentNullException => (400, "Bad Request"),
                UnauthorizedAccessException => (401, "Unauthorized"),
                KeyNotFoundException => (404, "Not Found"),
                _ => (500, "Internal Server Error")
            };
            
            var problemDetails = new
            {
                Status = statusCode,
                Title = title,
                Detail = exception.Message,
                Instance = httpContext.Request.Path
            };
            
            httpContext.Response.StatusCode = statusCode;
            
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            
            return true;
        }
    }
}
