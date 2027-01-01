
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Services.Interfaces;

public interface IRoomService
{
    Task<StorageRoomResponse> CreateAsync(
        CreateStorageRoomRequest request,
        CancellationToken ct = default);
}
