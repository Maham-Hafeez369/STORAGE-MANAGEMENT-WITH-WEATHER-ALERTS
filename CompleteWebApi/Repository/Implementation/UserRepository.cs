using CompleteWebApi.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using Dapper;

namespace CompleteWebApi.Repository.Implementation;

public class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;

    public UserRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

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

        return await db.QuerySingleOrDefaultAsync<User>(
            new CommandDefinition(
                sql,
                new { Email = email },
                cancellationToken: ct));
    }

   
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

        return await db.QuerySingleAsync<User>(
            new CommandDefinition(
                sql,
                user,
                cancellationToken: ct));
    }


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

        return await db.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { RoleId = roleId },
                cancellationToken: ct));
    }

}