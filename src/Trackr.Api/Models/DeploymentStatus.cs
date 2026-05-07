namespace Trackr.Api.Models;

public enum DeploymentStatus
{
    Queued,
    InProgress,
    Succeeded,
    Failed,
    RolledBack
}
