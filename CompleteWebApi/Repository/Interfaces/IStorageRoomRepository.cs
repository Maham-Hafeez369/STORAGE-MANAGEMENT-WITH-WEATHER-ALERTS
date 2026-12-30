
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
}
