using AzureAppServiceManager.Contracts;

namespace AzureAppServiceManager.Services;

/// <summary>
/// Defines supported Azure App Service management operations.
/// </summary>
public interface IAzureWebAppService
{
    Task<IReadOnlyCollection<WebAppResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<WebAppResponse?> GetAsync(string name, CancellationToken cancellationToken);
    Task<WebAppResponse> CreateAsync(CreateWebAppRequest request, CancellationToken cancellationToken);
    Task<WebAppResponse?> UpdateAsync(string name, UpdateWebAppRequest request, CancellationToken cancellationToken);
    Task<OperationResponse?> StartAsync(string name, CancellationToken cancellationToken);
    Task<OperationResponse?> StopAsync(string name, CancellationToken cancellationToken);
    Task<OperationResponse?> RestartAsync(string name, CancellationToken cancellationToken);
    Task<OperationResponse?> DeleteAsync(string name, string confirmation, CancellationToken cancellationToken);
}
