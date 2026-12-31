
using CompleteWebApi.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using Dapper;

namespace CompleteWebApi.Repository.Implementation;

/// <summary>
/// All SQL queries for storage rooms live here.
/// The service does not handle SQL or database connections.
/// This repository is responsible for creating storage rooms.
/// </summary>
public class StorageRoomRepository : IStorageRoomRepository
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<StorageRoomRepository> _logger;

    public StorageRoomRepository(
        IDbConnectionFactory factory,
        ILogger<StorageRoomRepository> logger)
    {
        _factory = factory;
        _logger = logger;
    }

    /// <summary>
    /// Inserts a new storage room and returns the created room.
    /// </summary>
    public async Task<StorageRoom> CreateAsync(
        StorageRoom room,
        CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO storage_rooms
                (location_id, room_name, capacity_kg, capacity_m3, operator_id)
            VALUES
                (@LocationId, @RoomName, @CapacityKg, @CapacityM3, @OperatorId);

            SELECT
                room_id,
                location_id,
                room_name,
                capacity_kg,
                capacity_m3,
                occupied_kg,
                occupied_m3,
                operational_status,
                is_active,
                operator_id
            FROM storage_rooms
            WHERE room_id = LAST_INSERT_ID();
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        var createdRoom = await db.QuerySingleAsync<StorageRoom>(
            new CommandDefinition(
                sql,
                room,
                cancellationToken: ct));

        _logger.LogInformation(
            "Created storage room with ID {RoomId} at location ID {LocationId}.",
            createdRoom.RoomId,
            createdRoom.LocationId);

        return createdRoom;
    }
}
