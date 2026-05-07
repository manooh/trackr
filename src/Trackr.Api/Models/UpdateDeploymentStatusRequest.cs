namespace Trackr.Api.Models;

public sealed class UpdateDeploymentStatusRequest
{
    public DeploymentStatus Status { get; init; }

    public string? Notes { get; init; }
}
