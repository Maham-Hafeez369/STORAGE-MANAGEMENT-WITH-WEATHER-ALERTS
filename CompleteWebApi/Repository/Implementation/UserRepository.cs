
using CompleteWebApi.Data;
using System.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Exceptions;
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




private async Task<int> InsertUserAsync(
    IDbConnection db,
    User user,
    IDbTransaction? transaction,
    CancellationToken ct)
{
    const string sql = """
        INSERT INTO users
            (full_name, email, password_hash, role_id, is_active)
        VALUES
            (@FullName, @Email, @PasswordHash, @RoleId, @IsActive);
        """;

    await db.ExecuteAsync(
        new CommandDefinition(
            sql,
            user,
            transaction,
            cancellationToken: ct));

    return await db.ExecuteScalarAsync<int>(
        new CommandDefinition(
            "SELECT LAST_INSERT_ID();",
            transaction: transaction,
            cancellationToken: ct));
}




    /// <summary>
    /// Inserts a new user and returns the created user with its role information.
    /// </summary>
public async Task<User> CreateAsync(
    User user,
    CancellationToken ct = default)
{
    const string selectUserSql = """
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
        WHERE u.user_id = @UserId;
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    int userId = await InsertUserAsync(
        db,
        user,
        null,
        ct);

    return await db.QuerySingleAsync<User>(
        new CommandDefinition(
            selectUserSql,
            new { UserId = userId },
            cancellationToken: ct));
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

public async Task<User> CreateManagerAsync(
    User user,
    int locationId,
    CancellationToken ct = default)
{
    const string insertManagerSql = """
        INSERT INTO manager (manager_id)
        VALUES (@ManagerId);
        """;

    const string assignLocationSql = """
        UPDATE locations
        SET manager_id = @ManagerId
        WHERE location_id = @LocationId
          AND is_active = 1
          AND manager_id IS NULL;
        """;

    const string selectUserSql = """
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
        WHERE u.user_id = @UserId;
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);
    using var transaction = db.BeginTransaction();

    try
    {
        // 1. Insert user and retrieve generated ID.
        int userId = await InsertUserAsync(
            db,
            user,
            transaction,
            ct);

        // 2. Create manager record.
        await db.ExecuteAsync(
            new CommandDefinition(
                insertManagerSql,
                new { ManagerId = userId },
                transaction,
                cancellationToken: ct));

        // 3. Assign manager to the selected location.
        int affectedRows = await db.ExecuteAsync(
            new CommandDefinition(
                assignLocationSql,
                new
                {
                    ManagerId = userId,
                    LocationId = locationId
                },
                transaction,
                cancellationToken: ct));

        if (affectedRows != 1)
        {
            throw new ConflictException(
                "The location is unavailable or already assigned to another manager.");
        }

        // 4. Retrieve created user.
        var createdManager = await db.QuerySingleAsync<User>(
            new CommandDefinition(
                selectUserSql,
                new { UserId = userId },
                transaction,
                cancellationToken: ct));

        // 5. Commit all operations.
        transaction.Commit();

        _logger.LogInformation(
            "Manager {UserId} created and assigned to location {LocationId}.",
            userId,
            locationId);

        return createdManager;
    }
    catch
    {
        transaction.Rollback();
        throw;
    }
}



public async Task<IEnumerable<Manager>> GetAllManagersAsync(
    CancellationToken ct = default)
{
    const string sql = """
        SELECT
            m.manager_id AS ManagerId,
            u.full_name AS FullName,
            u.email AS Email,
            l.location_id AS LocationId
        FROM manager m
        INNER JOIN users u
            ON u.user_id = m.manager_id
        LEFT JOIN locations l
            ON l.manager_id = m.manager_id
        ORDER BY m.manager_id;
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    return await db.QueryAsync<Manager>(
        new CommandDefinition(
            sql,
            cancellationToken: ct));
}

}
