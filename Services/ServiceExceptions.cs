namespace AzureAppServiceManager.Services;

/// <summary>
/// Raised when a requested resource already exists.
/// </summary>
public sealed class ResourceConflictException(string message)
    : Exception(message);

/// <summary>
/// Raised when a protected Azure resource is targeted for deletion.
/// </summary>
public sealed class ResourceProtectedException(string message)
    : Exception(message);

/// <summary>
/// Raised when a management request fails validation.
/// </summary>
public sealed class ValidationException(string message)
    : Exception(message);
