using CompleteWebApi.Models;

namespace CompleteWebApi.Repository.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken ct = default);

    Task<User> CreateAsync(
        User user,
        CancellationToken ct = default);
    Task<bool> ExistsByRoleIdAsync(
    int roleId,
    CancellationToken ct = default);

    Task<User> CreateManagerAsync(
    User user,
    int locationId,
    CancellationToken ct = default);

    Task<IEnumerable<Manager>> GetAllManagersAsync(
    CancellationToken ct = default);
}