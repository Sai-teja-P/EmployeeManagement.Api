using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;

namespace EmployeeManagementApi;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is BusinessValidationException)
        {
            string errorTitle = "Business validation failed";
            _logger.LogWarning(exception, "Business validation failed: {0}", exception.Message);
            await WriteErrorResponse(httpContext, StatusCodes.Status400BadRequest, exception.Message, errorTitle, cancellationToken);
        }
        else
        {
            string errorTitle = "Internal Server Error", errorMessage = "An unexpected error occurred.";
            _logger.LogError(exception, errorMessage);
            await WriteErrorResponse(httpContext, StatusCodes.Status500InternalServerError, errorMessage, errorTitle, cancellationToken);
        }
        return true;
    }

    private static async ValueTask WriteErrorResponse(HttpContext httpContext, int statusCode, string message, string title, CancellationToken cancellationToken)
    {
        httpContext.Response.StatusCode = statusCode;
        ProblemDetails problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = message,
            Instance = httpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, options:null, "application/problem+json", cancellationToken);
    }
}
