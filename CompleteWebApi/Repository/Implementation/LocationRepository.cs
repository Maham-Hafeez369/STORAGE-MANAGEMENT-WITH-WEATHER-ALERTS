using CompleteWebApi.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using Dapper;

namespace CompleteWebApi.Repository.Implementation;

public class LocationRepository : ILocationRepository
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<LocationRepository> _logger;

    public LocationRepository(
        IDbConnectionFactory factory,
        ILogger<LocationRepository> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    public async Task<bool> ManagerExistsAsync(
        int managerId,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM manager m
                INNER JOIN users u ON u.user_id = m.manager_id
                WHERE m.manager_id = @ManagerId
                  AND u.role_id = 2
                  AND u.is_active = 1
            );
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        return await db.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { ManagerId = managerId },
                cancellationToken: ct));
    }

    public async Task<bool> IsManagerAssignedAsync(
        int managerId,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM locations
                WHERE manager_id = @ManagerId
            );
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        return await db.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { ManagerId = managerId },
                cancellationToken: ct));
    }

    public async Task<Location> CreateAsync(
        Location location,
        CancellationToken ct = default)
    {
        const string insertSql = """
            INSERT INTO locations
                (
                    city_name,
                    country,
                    latitude,
                    longitude,
                    time_zone_id,
                    provider_place_id,
                    manager_id
                )
            VALUES
                (
                    @CityName,
                    @Country,
                    @Latitude,
                    @Longitude,
                    @TimeZoneId,
                    @ProviderPlaceId,
                    @ManagerId
                );
            """;

        const string selectSql = """
            SELECT
                l.location_id,
                l.city_name,
                l.country,
                l.latitude,
                l.longitude,
                l.time_zone_id,
                l.provider_place_id,
                l.manager_id,
                l.is_active,
                u.full_name AS manager_name
            FROM locations l
            LEFT JOIN manager m ON m.manager_id = l.manager_id
            LEFT JOIN users u ON u.user_id = m.manager_id
            WHERE l.location_id = @LocationId;
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);
        using var transaction = db.BeginTransaction();

        try
        {
            await db.ExecuteAsync(
                new CommandDefinition(
                    insertSql,
                    location,
                    transaction,
                    cancellationToken: ct));

            int locationId = await db.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    "SELECT LAST_INSERT_ID();",
                    transaction: transaction,
                    cancellationToken: ct));

            var createdLocation = await db.QuerySingleAsync<Location>(
                new CommandDefinition(
                    selectSql,
                    new { LocationId = locationId },
                    transaction,
                    cancellationToken: ct));

            transaction.Commit();

            _logger.LogInformation(
                "Created location with ID {LocationId}.",
                locationId);

            return createdLocation;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
    public async Task<bool> LocationExistsAsync(
    int locationId,
    CancellationToken ct = default)
{
    const string sql = """
        SELECT EXISTS (
            SELECT 1
            FROM locations
            WHERE location_id = @LocationId
        );
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    return await db.ExecuteScalarAsync<bool>(
        new CommandDefinition(
            sql,
            new { LocationId = locationId },
            cancellationToken: ct));
}


public async Task<bool> IsLocationAssignedAsync(
    int locationId,
    CancellationToken ct = default)
{
    const string sql = """
        SELECT EXISTS (
            SELECT 1
            FROM locations
            WHERE location_id = @LocationId
              AND manager_id IS NOT NULL
        );
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    return await db.ExecuteScalarAsync<bool>(
        new CommandDefinition(
            sql,
            new { LocationId = locationId },
            cancellationToken: ct));
}

public async Task<bool> IsLocationActiveAsync(
    int locationId,
    CancellationToken ct = default)
{
    const string sql = """
        SELECT EXISTS (
            SELECT 1
            FROM locations
            WHERE location_id = @LocationId
              AND is_active = 1
        );
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    return await db.ExecuteScalarAsync<bool>(
        new CommandDefinition(
            sql,
            new { LocationId = locationId },
            cancellationToken: ct));
}

public async Task<IEnumerable<Location>> GetAllAsync(
    CancellationToken ct = default)
{
    const string sql = """
        SELECT
            location_id AS LocationId,
            city_name AS CityName,
            country AS Country,
            latitude AS Latitude,
            longitude AS Longitude,
            time_zone_id AS TimeZoneId,
            provider_place_id AS ProviderPlaceId,
            manager_id AS ManagerId,
            is_active AS IsActive
        FROM locations
        ORDER BY location_id;
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    return await db.QueryAsync<Location>(
        new CommandDefinition(
            sql,
            cancellationToken: ct));
}



/// <summary>
/// Retrieves only active locations for automatic weather monitoring.
/// </summary>
public async Task<IEnumerable<Location>> GetActiveLocationsAsync(
    CancellationToken ct = default)
{
    const string sql = """
        SELECT
            location_id AS LocationId,
            city_name AS CityName,
            country AS Country,
            latitude AS Latitude,
            longitude AS Longitude,
            time_zone_id AS TimeZoneId,
            provider_place_id AS ProviderPlaceId,
            manager_id AS ManagerId,
            is_active AS IsActive
        FROM locations
        WHERE is_active = 1
        ORDER BY location_id;
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    return await db.QueryAsync<Location>(
        new CommandDefinition(
            sql,
            cancellationToken: ct));
}

}