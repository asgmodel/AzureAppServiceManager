namespace AzureAppServiceManager.Contracts;

/// <summary>
/// Safe Web App information returned by the management API.
/// </summary>
public sealed record WebAppResponse(
    string Name,
    string ResourceId,
    string Location,
    string? State,
    string? DefaultHostName,
    bool HttpsOnly,
    bool Enabled,
    IReadOnlyDictionary<string, string> Tags,
    bool DryRun = false);
