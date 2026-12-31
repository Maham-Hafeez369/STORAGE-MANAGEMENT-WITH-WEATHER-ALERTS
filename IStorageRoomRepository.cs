
using CompleteWebApi.Models;

namespace CompleteWebApi.Repository.Interfaces;

/// <summary>
/// Defines database operations for storage rooms.
/// </summary>
public interface IStorageRoomRepository
{
    /// <summary>
    /// Creates a storage room and returns the saved room.
    /// </summary>
    Task<StorageRoom> CreateAsync(
        StorageRoom room,
        CancellationToken ct = default);

    /// <summary>True if the location is active and belongs to this manager.</summary>
    Task<bool> IsManagersLocationAsync(
        int locationId,
        int managerId,
        CancellationToken ct = default);

    /// <summary>True if the user is an active Room Operator.</summary>
    Task<bool> OperatorExistsAsync(
        int operatorId,
        CancellationToken ct = default);

    /// <summary>True if the location already has a room with this name.</summary>
    Task<bool> RoomNameExistsAsync(
        int locationId,
        string roomName,
        CancellationToken ct = default);
}
