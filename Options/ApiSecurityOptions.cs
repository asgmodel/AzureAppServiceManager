using System.ComponentModel.DataAnnotations;

namespace AzureAppServiceManager.Options;

/// <summary>
/// Security configuration for management endpoints.
/// </summary>
public sealed class ApiSecurityOptions
{
    public const string SectionName = "ApiSecurity";

    /// <summary>
    /// API key required in the X-API-Key request header.
    /// Store this value in environment variables or Azure Key Vault.
    /// </summary>
    [Required]
    [MinLength(24)]
    public string ApiKey { get; init; } = string.Empty;
}
