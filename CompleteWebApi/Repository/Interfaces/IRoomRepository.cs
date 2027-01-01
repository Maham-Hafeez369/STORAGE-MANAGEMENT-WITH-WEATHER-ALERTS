
using CompleteWebApi.Models;

namespace CompleteWebApi.Repository.Interfaces;

public interface IRoomRepository
{
    Task<StorageRoom> CreateAsync(
        StorageRoom room,
        CancellationToken ct = default);

    Task<bool> RoomNameExistsAsync(
        int locationId,
        string roomName,
        CancellationToken ct = default);

    Task<bool> OperatorExistsAsync(
        int operatorId,
        CancellationToken ct = default);
}
