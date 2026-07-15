using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Common.Exceptions;

namespace Szeits.WebApi.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, errors, errorCode) = exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()) as IDictionary<string, string[]>,
                null as string),

            NotFoundException => (StatusCodes.Status404NotFound, exception.Message, null, null),
            ForbiddenAccessException => (StatusCodes.Status403Forbidden, exception.Message, null, null),
            ConflictException => (StatusCodes.Status409Conflict, exception.Message, null, null),
            AuthenticationException authException => (StatusCodes.Status401Unauthorized, authException.Message, null, authException.ErrorCode),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", null, null),
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception for {Method} {Path}", httpContext.Request.Method, httpContext.Request.Path);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Extensions = { ["traceId"] = httpContext.TraceIdentifier },
        };
        if (errors is not null) problemDetails.Extensions["errors"] = errors;
        if (errorCode is not null) problemDetails.Extensions["errorCode"] = errorCode;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
