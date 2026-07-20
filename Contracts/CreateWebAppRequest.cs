using System.ComponentModel.DataAnnotations;

namespace AzureAppServiceManager.Contracts;

/// <summary>
/// Request used to provision a new Azure App Service Web App.
/// </summary>
public sealed class CreateWebAppRequest
{
    /// <summary>
    /// Globally unique App Service name.
    /// </summary>
    [Required]
    [RegularExpression("^[a-zA-Z0-9-]{2,60}$")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Azure region, for example: eastus or uaenorth.
    /// </summary>
    [Required]
    public string Location { get; init; } = string.Empty;

    /// <summary>
    /// Complete Azure resource ID of an existing App Service Plan.
    /// </summary>
    [Required]
    public string AppServicePlanResourceId { get; init; } = string.Empty;

    /// <summary>
    /// Forces HTTPS-only access.
    /// </summary>
    public bool HttpsOnly { get; init; } = true;

    /// <summary>
    /// Enables the Web App after creation.
    /// </summary>
    public bool Enabled { get; init; } = true;

    /// <summary>
    /// Optional Azure resource tags.
    /// </summary>
    public Dictionary<string, string> Tags { get; init; } = new();
}
