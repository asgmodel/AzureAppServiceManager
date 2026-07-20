using AzureAppServiceManager.Contracts;
using AzureAppServiceManager.Services;
using Microsoft.AspNetCore.Mvc;

namespace AzureAppServiceManager.Controllers;

/// <summary>
/// Manages Azure App Service Web Apps in the configured resource group.
/// </summary>
[ApiController]
[Route("api/azure/web-apps")]
public sealed class AzureWebAppsController(
    IAzureWebAppService service)
    : ControllerBase
{
    /// <summary>
    /// Lists all Web Apps in the configured resource group.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<WebAppResponse>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<WebAppResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await service.GetAllAsync(cancellationToken));
    }

    /// <summary>
    /// Gets one Web App by name.
    /// </summary>
    [HttpGet("{name}")]
    [ProducesResponseType<WebAppResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WebAppResponse>> Get(
        string name,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAsync(name, cancellationToken);

        return result is null
            ? NotFound(new { message = $"Web App '{name}' was not found." })
            : Ok(result);
    }

    /// <summary>
    /// Creates a Web App in an existing App Service Plan.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<WebAppResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<WebAppResponse>> Create(
        [FromBody] CreateWebAppRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(Get),
            new { name = result.Name },
            result);
    }

    /// <summary>
    /// Updates selected Web App properties.
    /// </summary>
    [HttpPatch("{name}")]
    [ProducesResponseType<WebAppResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WebAppResponse>> Update(
        string name,
        [FromBody] UpdateWebAppRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(
            name,
            request,
            cancellationToken);

        return result is null
            ? NotFound(new { message = $"Web App '{name}' was not found." })
            : Ok(result);
    }

    /// <summary>
    /// Starts a stopped Web App.
    /// </summary>
    [HttpPost("{name}/start")]
    public async Task<ActionResult<OperationResponse>> Start(
        string name,
        CancellationToken cancellationToken)
    {
        var result = await service.StartAsync(name, cancellationToken);
        return result is null ? NotFound() : Accepted(result);
    }

    /// <summary>
    /// Stops a running Web App.
    /// </summary>
    [HttpPost("{name}/stop")]
    public async Task<ActionResult<OperationResponse>> Stop(
        string name,
        CancellationToken cancellationToken)
    {
        var result = await service.StopAsync(name, cancellationToken);
        return result is null ? NotFound() : Accepted(result);
    }

    /// <summary>
    /// Restarts a Web App.
    /// </summary>
    [HttpPost("{name}/restart")]
    public async Task<ActionResult<OperationResponse>> Restart(
        string name,
        CancellationToken cancellationToken)
    {
        var result = await service.RestartAsync(name, cancellationToken);
        return result is null ? NotFound() : Accepted(result);
    }

    /// <summary>
    /// Permanently deletes a Web App.
    /// The X-Confirm-Resource header must exactly equal the Web App name.
    /// </summary>
    [HttpDelete("{name}")]
    public async Task<ActionResult<OperationResponse>> Delete(
        string name,
        [FromHeader(Name = "X-Confirm-Resource")] string confirmation,
        CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(
            name,
            confirmation,
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }
}
