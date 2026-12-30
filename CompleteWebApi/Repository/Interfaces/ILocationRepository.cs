using CompleteWebApi.Models;

namespace CompleteWebApi.Repository.Interfaces;

public interface ILocationRepository
{
    Task<bool> ManagerExistsAsync(
        int managerId,
        CancellationToken ct = default);

    Task<bool> IsManagerAssignedAsync(
        int managerId,
        CancellationToken ct = default);

    Task<Location> CreateAsync(
        Location location,
        CancellationToken ct = default);
}