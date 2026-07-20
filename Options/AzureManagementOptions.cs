using System.ComponentModel.DataAnnotations;

namespace AzureAppServiceManager.Options;

/// <summary>
/// Configuration used to locate and control Azure resources.
/// </summary>
public sealed class AzureManagementOptions
{
    public const string SectionName = "AzureManagement";

    /// <summary>
    /// Azure subscription containing the managed App Services.
    /// </summary>
    [Required]
    public string SubscriptionId { get; init; } = string.Empty;

    /// <summary>
    /// Resource group that contains the managed App Services.
    /// </summary>
    [Required]
    public string ResourceGroupName { get; init; } = string.Empty;

    /// <summary>
    /// When enabled, mutation endpoints validate and log requests without changing Azure.
    /// </summary>
    public bool DryRun { get; init; }

    /// <summary>
    /// Names of protected applications that cannot be deleted.
    /// </summary>
    public HashSet<string> ProtectedWebApps { get; init; } =
        new(StringComparer.OrdinalIgnoreCase);
}
