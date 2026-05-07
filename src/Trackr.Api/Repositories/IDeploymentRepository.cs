using Trackr.Api.Models;

namespace Trackr.Api.Repositories;

public interface IDeploymentRepository
{
    Task<IReadOnlyCollection<Deployment>> GetAllAsync(
        string? environment = null,
        string? serviceName = null,
        DeploymentStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<Deployment?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Deployment?> GetLatestAsync(string? environment = null, CancellationToken cancellationToken = default);

    Task<Deployment> AddAsync(CreateDeploymentRequest request, CancellationToken cancellationToken = default);

    Task<Deployment?> UpdateStatusAsync(
        Guid id,
        UpdateDeploymentStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
