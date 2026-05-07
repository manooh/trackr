using System.ComponentModel.DataAnnotations;

namespace Trackr.Api.Models;

public sealed class CreateDeploymentRequest
{
    [Required]
    [MinLength(2)]
    public required string ServiceName { get; init; }

    [Required]
    [MinLength(2)]
    public required string Environment { get; init; }

    [Required]
    [MinLength(1)]
    public required string Version { get; init; }

    public DeploymentStatus Status { get; init; } = DeploymentStatus.Queued;

    [Required]
    [MinLength(2)]
    public required string DeployedBy { get; init; }

    public string? CommitSha { get; init; }

    public string? Notes { get; init; }
}
