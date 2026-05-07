using Trackr.Api.Models;
using Trackr.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Trackr.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DeploymentsController : ControllerBase
{
    private readonly IDeploymentRepository _repository;

    public DeploymentsController(IDeploymentRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<Deployment>>> GetDeployments(
        [FromQuery] string? environment,
        [FromQuery] string? serviceName,
        [FromQuery] DeploymentStatus? status,
        CancellationToken cancellationToken)
    {
        var deployments = await _repository.GetAllAsync(
            environment,
            serviceName,
            status,
            cancellationToken);

        return Ok(deployments);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Deployment>> GetDeployment(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deployment = await _repository.GetByIdAsync(id, cancellationToken);

        return deployment is null
            ? NotFound()
            : Ok(deployment);
    }

    [HttpGet("latest")]
    public async Task<ActionResult<Deployment>> GetLatestDeployment(
        [FromQuery] string? environment,
        CancellationToken cancellationToken)
    {
        var deployment = await _repository.GetLatestAsync(environment, cancellationToken);

        return deployment is null
            ? NotFound()
            : Ok(deployment);
    }

    [HttpPost]
    public async Task<ActionResult<Deployment>> CreateDeployment(
        CreateDeploymentRequest request,
        CancellationToken cancellationToken)
    {
        var deployment = await _repository.AddAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetDeployment),
            new { id = deployment.Id },
            deployment);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<ActionResult<Deployment>> UpdateDeploymentStatus(
        Guid id,
        UpdateDeploymentStatusRequest request,
        CancellationToken cancellationToken)
    {
        var deployment = await _repository.UpdateStatusAsync(id, request, cancellationToken);

        return deployment is null
            ? NotFound()
            : Ok(deployment);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteDeployment(  
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);

        return deleted
            ? NoContent()
            : NotFound();
    }
}
