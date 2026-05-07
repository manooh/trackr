namespace Trackr.Api.Models;

public sealed class Deployment
{
    public Guid Id { get; set; }

    public required string ServiceName { get; set; }

    public required string Environment { get; set; }

    public required string Version { get; set; }

    public DeploymentStatus Status { get; set; }

    public required string DeployedBy { get; set; }

    public DateTimeOffset DeployedAt { get; set; }

    public string? CommitSha { get; set; }

    public string? Notes { get; set; }
}
