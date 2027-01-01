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

    Task<bool> LocationExistsAsync(
    int locationId,
    CancellationToken ct = default);

    Task<bool> IsLocationAssignedAsync(
    int locationId,
    CancellationToken ct = default);


    Task<bool> IsLocationActiveAsync(
    int locationId,
    CancellationToken ct = default);
    Task<IEnumerable<Location>> GetAllAsync(
    CancellationToken ct = default);

    Task<IEnumerable<Location>> GetActiveLocationsAsync(
    CancellationToken ct = default);
}