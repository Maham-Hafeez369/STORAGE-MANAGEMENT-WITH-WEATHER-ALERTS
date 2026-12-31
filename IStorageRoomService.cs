
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Services.Interfaces;

/// <summary>
/// Defines business operations for storage rooms.
/// </summary>
public interface IStorageRoomService
{
    /// <summary>
    /// Creates a storage room after validating the request.
    /// </summary>
    Task<StorageRoomResponse> CreateAsync(
        CreateStorageRoomRequest request,
        int managerId,
        CancellationToken ct = default);
}
