namespace AzureAppServiceManager.Contracts;

/// <summary>
/// Standard response returned by state-changing operations.
/// </summary>
public sealed record OperationResponse(
    string ResourceName,
    string Operation,
    string Status,
    bool DryRun);
