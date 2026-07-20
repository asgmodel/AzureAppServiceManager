using Azure;
using AzureAppServiceManager.Services;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AzureAppServiceManager.Middleware;

/// <summary>
/// Converts application and Azure SDK exceptions into safe RFC 7807 responses.
/// </summary>
public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            ValidationException => (
                StatusCodes.Status400BadRequest,
                "Invalid request"),

            ResourceConflictException => (
                StatusCodes.Status409Conflict,
                "Resource conflict"),

            ResourceProtectedException => (
                StatusCodes.Status403Forbidden,
                "Protected resource"),

            RequestFailedException azure when azure.Status == 404 => (
                StatusCodes.Status404NotFound,
                "Azure resource not found"),

            RequestFailedException azure when azure.Status == 403 => (
                StatusCodes.Status403Forbidden,
                "Azure authorization failed"),

            RequestFailedException azure when azure.Status == 409 => (
                StatusCodes.Status409Conflict,
                "Azure resource conflict"),

            _ => (
                StatusCodes.Status500InternalServerError,
                "Unexpected server error")
        };

        logger.LogError(
            exception,
            "Request failed with status {StatusCode}. TraceId: {TraceId}",
            status,
            httpContext.TraceIdentifier);

        var details = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == 500
                ? "The operation failed. Review the server logs using the trace identifier."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        details.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            details,
            cancellationToken);

        return true;
    }
}
