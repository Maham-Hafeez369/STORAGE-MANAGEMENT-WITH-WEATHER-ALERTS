
using Dapper;
using MySqlConnector;
using CompleteWebApi.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Exceptions;

namespace CompleteWebApi.Repository;

public class RoomRepository : IRoomRepository
{
    private readonly IDbConnectionFactory _factory;

    public RoomRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    public async Task<StorageRoom> CreateAsync(
        StorageRoom room,
        CancellationToken ct = default)
    {
        const string insertSql = """
            INSERT INTO storage_rooms
            (
                location_id,
                room_name,
                capacity_kg,
                capacity_m3,
                occupied_kg,
                occupied_m3,
                operational_status,
                is_active,
                operator_id
            )
            VALUES
            (
                @LocationId,
                @RoomName,
                @CapacityKg,
                @CapacityM3,
                @OccupiedKg,
                @OccupiedM3,
                @OperationalStatus,
                @IsActive,
                @OperatorId
            );
            """;

        const string selectSql = """
            SELECT
                room_id AS RoomId,
                location_id AS LocationId,
                room_name AS RoomName,
                capacity_kg AS CapacityKg,
                capacity_m3 AS CapacityM3,
                occupied_kg AS OccupiedKg,
                occupied_m3 AS OccupiedM3,
                operational_status AS OperationalStatus,
                is_active AS IsActive,
                operator_id AS OperatorId
            FROM storage_rooms
            WHERE room_id = @RoomId;
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        try
        {
            await db.ExecuteAsync(
                new CommandDefinition(
                    insertSql,
                    room,
                    cancellationToken: ct));

            var roomId = await db.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    "SELECT LAST_INSERT_ID();",
                    cancellationToken: ct));

            return await db.QuerySingleAsync<StorageRoom>(
                new CommandDefinition(
                    selectSql,
                    new { RoomId = roomId },
                    cancellationToken: ct));
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            throw new ConflictException(
                "A room with this name already exists at this location.");
        }
    }

    public async Task<bool> RoomNameExistsAsync(
        int locationId,
        string roomName,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1
                FROM storage_rooms
                WHERE location_id = @LocationId
                  AND room_name = @RoomName
            );
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        return await db.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new
                {
                    LocationId = locationId,
                    RoomName = roomName
                },
                cancellationToken: ct));
    }

    public async Task<bool> OperatorExistsAsync(
        int operatorId,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1
                FROM operator o
                INNER JOIN users u
                    ON u.user_id = o.operator_id
                WHERE o.operator_id = @OperatorId
                  AND u.role_id = 3
                  AND u.is_active = 1
            );
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        return await db.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new { OperatorId = operatorId },
                cancellationToken: ct));
    }
}
