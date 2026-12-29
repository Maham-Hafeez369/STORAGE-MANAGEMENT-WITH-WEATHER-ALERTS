
using CompleteWebApi.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using Dapper;

namespace CompleteWebApi.Repository.Implementation;

/// <summary>
/// All SQL queries for users live here.
/// The service does not handle SQL or database connections.
/// This repository is responsible for retrieving and creating users.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(
        IDbConnectionFactory factory,
        ILogger<UserRepository> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    /// <summary>
    /// Finds a user by email and retrieves the associated role name.
    /// Returns null when no matching user exists.
    /// </summary>
    public async Task<User?> GetByEmailAsync(
        string email,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                u.user_id,
                u.full_name,
                u.email,
                u.password_hash,
                u.role_id,
                u.is_active,
                u.created_at,
                u.updated_at,
                r.role_name
            FROM users u
            INNER JOIN roles r ON r.role_id = u.role_id
            WHERE u.email = @Email
            LIMIT 1;
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        var user = await db.QuerySingleOrDefaultAsync<User>(
            new CommandDefinition(
                sql,
                new { Email = email },
                cancellationToken: ct));

        _logger.LogDebug(
            "User lookup completed. UserFound: {UserFound}.",
            user != null);

        return user;
    }

    /// <summary>
    /// Inserts a new user and returns the created user with its role information.
    /// </summary>
    public async Task<User> CreateAsync(
        User user,
        CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO users
                (full_name, email, password_hash, role_id, is_active)
            VALUES
                (@FullName, @Email, @PasswordHash, @RoleId, @IsActive);

            SELECT
                u.user_id,
                u.full_name,
                u.email,
                u.password_hash,
                u.role_id,
                u.is_active,
                u.created_at,
                u.updated_at,
                r.role_name
            FROM users u
            INNER JOIN roles r ON r.role_id = u.role_id
            WHERE u.user_id = LAST_INSERT_ID();
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        var createdUser = await db.QuerySingleAsync<User>(
            new CommandDefinition(
                sql,
                user,
                cancellationToken: ct));

        _logger.LogInformation(
            "Created user with ID {UserId} and role ID {RoleId}.",
            createdUser.UserId,
            createdUser.RoleId);

        return createdUser;
    }

    /// <summary>
    /// Checks whether at least one user exists with the specified role ID.
    /// </summary>
    public async Task<bool> ExistsByRoleIdAsync(
        int roleId,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM users
                WHERE role_id = @RoleId
            );
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        var exists = await db.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { RoleId = roleId },
                cancellationToken: ct));

        _logger.LogDebug(
            "Checked whether users exist with role ID {RoleId}. Exists: {Exists}.",
            roleId,
            exists);

        return exists;
    }
}
