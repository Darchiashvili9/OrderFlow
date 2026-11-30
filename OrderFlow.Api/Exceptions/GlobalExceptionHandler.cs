using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace OrderFlow.Api.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            string message;
            switch (exception)
            {
                case ValidationException:
                    message = exception.Message;
                    httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                    break;
                case DomainException:
                    message = exception.Message;
                    httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                    break;
                case NotFoundException:
                    message = exception.Message;
                    httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                    break;
                case DbUpdateConcurrencyException:
                    message = "The record was changed by someone else. Reload and try again";
                    httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
                    break;
                default:
                    message = "An unexpected error occurred";
                    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    _logger.LogError(exception, "Unhandled exception occurred");
                    break;
            }

            await httpContext.Response.WriteAsJsonAsync(new
            {
                Message = message
            }, cancellationToken);

            return true;
        }
    }
}