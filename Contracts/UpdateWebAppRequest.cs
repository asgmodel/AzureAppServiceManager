using System.ComponentModel.DataAnnotations;

namespace AzureAppServiceManager.Contracts;

/// <summary>
/// Request used to update selected Web App properties.
/// </summary>
public sealed class UpdateWebAppRequest
{
    public bool? HttpsOnly { get; init; }

    public bool? Enabled { get; init; }

    /// <summary>
    /// Optional complete resource ID of a different App Service Plan.
    /// </summary>
    public string? AppServicePlanResourceId { get; init; }

    /// <summary>
    /// Tags to merge into the resource.
    /// </summary>
    public Dictionary<string, string>? Tags { get; init; }
}
