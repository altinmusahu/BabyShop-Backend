using BabyShop.Domain.Utils.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace BabyShop.CommonApi.ExceptionHandler;

/// <summary>
/// Turns exceptions into ProblemDetails responses with the right status code
/// </summary>
public class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "Not found"),
            BusinessRuleException => (StatusCodes.Status400BadRequest, "Request not allowed"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Not logged in"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden"),
            ConflictException => (StatusCodes.Status409Conflict, "Not possible in this state"),
            UnprocessableException => (StatusCodes.Status422UnprocessableEntity, "Not available"),
            PaymentProviderException => (StatusCodes.Status502BadGateway, "The payment provider did not answer as expected"),
            NotConfiguredException => (StatusCodes.Status503ServiceUnavailable, "Not available at the moment"),
            // Body or parameters that cannot be read
            BadHttpRequestException badRequest => (badRequest.StatusCode, "Invalid request"),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "The record was changed by someone else, please try again"),
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                => (StatusCodes.Status409Conflict, "A record with these values already exists"),
            _ => (StatusCodes.Status500InternalServerError, "Something went wrong")
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);

        if (exception is PaymentProviderException)
            logger.LogWarning("{Method} {Path}: {Reason}", httpContext.Request.Method, httpContext.Request.Path, exception.Message);

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                // Only our own messages are shown; internal errors stay in the log
                Detail = exception is NotFoundException or BusinessRuleException or UnauthorizedException or ForbiddenException
                    or ConflictException or UnprocessableException or NotConfiguredException
                    ? exception.Message
                    : null
            }
        });
    }
}
