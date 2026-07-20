using System.Security.Cryptography;
using System.Text;
using AzureAppServiceManager.Options;
using Microsoft.Extensions.Options;

namespace AzureAppServiceManager.Middleware;

/// <summary>
/// Protects management endpoints using a constant-time API-key comparison.
/// </summary>
public sealed class ApiKeyMiddleware
{
    public const string HeaderName = "X-API-Key";

    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IOptions<ApiSecurityOptions> securityOptions)
    {
        if (context.Request.Path.StartsWithSegments("/health") ||
            context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var supplied))
        {
            await WriteUnauthorizedAsync(context);
            return;
        }

        var expectedBytes = Encoding.UTF8.GetBytes(securityOptions.Value.ApiKey);
        var suppliedBytes = Encoding.UTF8.GetBytes(supplied.ToString());

        if (expectedBytes.Length != suppliedBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(
                expectedBytes,
                suppliedBytes))
        {
            await WriteUnauthorizedAsync(context);
            return;
        }

        await _next(context);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(new
        {
            type = "https://httpstatuses.com/401",
            title = "Unauthorized",
            status = 401,
            detail = $"A valid {HeaderName} header is required."
        });
    }
}
