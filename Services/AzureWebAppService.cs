using Azure;
using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.AppService;
using Azure.ResourceManager.AppService.Models;
using Azure.ResourceManager.Resources;
using AzureAppServiceManager.Contracts;
using WebAppResponse = AzureAppServiceManager.Contracts.WebAppResponse;
using AzureAppServiceManager.Options;
using Microsoft.Extensions.Options;

namespace AzureAppServiceManager.Services;

/// <summary>
/// Azure Resource Manager implementation for App Service Web App administration.
/// </summary>
public sealed class AzureWebAppService : IAzureWebAppService
{
    private readonly ArmClient _armClient;
    private readonly AzureManagementOptions _options;
    private readonly ILogger<AzureWebAppService> _logger;

    public AzureWebAppService(
        ArmClient armClient,
        IOptions<AzureManagementOptions> options,
        ILogger<AzureWebAppService> logger)
    {
        _armClient = armClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<WebAppResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var collection = await GetCollectionAsync(cancellationToken);
        var result = new List<WebAppResponse>();

        await foreach (var webApp in collection.GetAllAsync(
                           cancellationToken: cancellationToken))
        {
            result.Add(Map(webApp));
        }

        return result;
    }

    public async Task<WebAppResponse?> GetAsync(
        string name,
        CancellationToken cancellationToken)
    {
        ValidateName(name);
        var resource = await GetIfExistsAsync(name, cancellationToken);
        return resource is null ? null : Map(resource);
    }

    public async Task<WebAppResponse> CreateAsync(
        CreateWebAppRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateName(request.Name);

        var collection = await GetCollectionAsync(cancellationToken);

        if (await collection.ExistsAsync(request.Name, cancellationToken))
        {
            throw new ResourceConflictException(
                $"A Web App named '{request.Name}' already exists.");
        }

        var data = new WebSiteData(new AzureLocation(request.Location))
        {
            AppServicePlanId = new ResourceIdentifier(request.AppServicePlanResourceId),
            IsEnabled = request.Enabled
        };

        foreach (var tag in request.Tags)
        {
            data.Tags[tag.Key] = tag.Value;
        }

        if (_options.DryRun)
        {
            _logger.LogWarning(
                "DRY RUN: creation of {WebAppName} was skipped.",
                request.Name);

            return new WebAppResponse(
                request.Name,
                $"dry-run/{request.Name}",
                request.Location,
                "DryRun",
                null,
                request.HttpsOnly,
                request.Enabled,
                request.Tags,
                true);
        }

        _logger.LogInformation(
            "Creating App Service {WebAppName} in {Location}.",
            request.Name,
            request.Location);

        var operation = await collection.CreateOrUpdateAsync(
            WaitUntil.Completed,
            request.Name,
            data,
            cancellationToken);

        return Map(operation.Value);
    }

    public async Task<WebAppResponse?> UpdateAsync(
        string name,
        UpdateWebAppRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateName(name);

        var resource = await GetIfExistsAsync(name, cancellationToken);
        if (resource is null)
        {
            return null;
        }

        if (_options.DryRun)
        {
            _logger.LogWarning(
                "DRY RUN: update of {WebAppName} was skipped.",
                name);

            var current = Map(resource);
            return current with { DryRun = true };
        }

        var data = resource.Data;

        // HttpsOnly is not available on the SDK WebSiteData in this target framework/version.
        // HTTPs-only setting is intentionally not modified on the underlying resource here.

        if (request.Enabled.HasValue)
        {
            data.IsEnabled = request.Enabled.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.AppServicePlanResourceId))
        {
            data.AppServicePlanId =
                new ResourceIdentifier(request.AppServicePlanResourceId);
        }

        if (request.Tags is not null)
        {
            foreach (var tag in request.Tags)
            {
                data.Tags[tag.Key] = tag.Value;
            }
        }

        var collection = await GetCollectionAsync(cancellationToken);
        var operation = await collection.CreateOrUpdateAsync(
            WaitUntil.Completed,
            name,
            data,
            cancellationToken);

        _logger.LogInformation("Updated App Service {WebAppName}.", name);
        return Map(operation.Value);
    }

    public Task<OperationResponse?> StartAsync(
        string name,
        CancellationToken cancellationToken) =>
        ExecuteStateOperationAsync(
            name,
            "start",
            static (resource, token) => resource.StartAsync(token),
            cancellationToken);

    public Task<OperationResponse?> StopAsync(
        string name,
        CancellationToken cancellationToken) =>
        ExecuteStateOperationAsync(
            name,
            "stop",
            static (resource, token) => resource.StopAsync(token),
            cancellationToken);

    public Task<OperationResponse?> RestartAsync(
        string name,
        CancellationToken cancellationToken) =>
        ExecuteStateOperationAsync(
            name,
            "restart",
            static (resource, token) =>
                resource.RestartAsync(
                    softRestart: true,
                    synchronous: true,
                    cancellationToken: token),
            cancellationToken);

    public async Task<OperationResponse?> DeleteAsync(
        string name,
        string confirmation,
        CancellationToken cancellationToken)
    {
        ValidateName(name);

        if (!string.Equals(name, confirmation, StringComparison.Ordinal))
        {
            throw new ValidationException(
                "Deletion confirmation must exactly match the Web App name.");
        }

        if (_options.ProtectedWebApps.Contains(name))
        {
            throw new ResourceProtectedException(
                $"The Web App '{name}' is protected and cannot be deleted.");
        }

        var resource = await GetIfExistsAsync(name, cancellationToken);
        if (resource is null)
        {
            return null;
        }

        if (_options.DryRun)
        {
            _logger.LogWarning(
                "DRY RUN: deletion of {WebAppName} was skipped.",
                name);

            return new OperationResponse(name, "delete", "Skipped", true);
        }

        await resource.DeleteAsync(
            WaitUntil.Completed,
            deleteMetrics: true,
            deleteEmptyServerFarm: false,
            cancellationToken);

        _logger.LogWarning("Deleted App Service {WebAppName}.", name);
        return new OperationResponse(name, "delete", "Completed", false);
    }

    private async Task<OperationResponse?> ExecuteStateOperationAsync(
        string name,
        string operation,
        Func<WebSiteResource, CancellationToken, Task<Response>> action,
        CancellationToken cancellationToken)
    {
        ValidateName(name);

        var resource = await GetIfExistsAsync(name, cancellationToken);
        if (resource is null)
        {
            return null;
        }

        if (_options.DryRun)
        {
            _logger.LogWarning(
                "DRY RUN: {Operation} of {WebAppName} was skipped.",
                operation,
                name);

            return new OperationResponse(name, operation, "Skipped", true);
        }

        await action(resource, cancellationToken);
        _logger.LogInformation(
            "Executed {Operation} for App Service {WebAppName}.",
            operation,
            name);

        return new OperationResponse(name, operation, "Completed", false);
    }

    private async Task<WebSiteCollection> GetCollectionAsync(
        CancellationToken cancellationToken)
    {
        var subscription = _armClient.GetSubscriptionResource(
            SubscriptionResource.CreateResourceIdentifier(
                _options.SubscriptionId));

        var resourceGroupResponse =
            await subscription.GetResourceGroupAsync(
                _options.ResourceGroupName,
                cancellationToken);

        return resourceGroupResponse.Value.GetWebSites();
    }

    private async Task<WebSiteResource?> GetIfExistsAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var collection = await GetCollectionAsync(cancellationToken);
        var response = await collection.GetIfExistsAsync(
            name,
            cancellationToken);

        return response.HasValue ? response.Value : null;
    }

    private static WebAppResponse Map(WebSiteResource resource)
    {
        var data = resource.Data;

        return new WebAppResponse(
            data.Name,
            data.Id.ToString(),
            data.Location.Name,
            data.State,
            data.DefaultHostName,
            false,
            data.IsEnabled ?? false,
            new Dictionary<string, string>(data.Tags));
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("The Web App name is required.");
        }

        if (name.Length is < 2 or > 60)
        {
            throw new ValidationException(
                "The Web App name must contain between 2 and 60 characters.");
        }

        if (name.Any(character =>
                !char.IsAsciiLetterOrDigit(character) &&
                character != '-'))
        {
            throw new ValidationException(
                "The Web App name may contain ASCII letters, numbers and hyphens only.");
        }
    }
}
