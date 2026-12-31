using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Exceptions;
using CompleteWebApi.Mapping;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;

namespace CompleteWebApi.Services.Implementation;

public class StorageRoomService : IStorageRoomService
{
    private readonly IStorageRoomRepository _roomRepository;

    public StorageRoomService(IStorageRoomRepository roomRepository)
    {
        _roomRepository = roomRepository;
    }

    public async Task<StorageRoomResponse> CreateAsync(
        CreateStorageRoomRequest request,
        int managerId,
        CancellationToken ct = default)
    {
        var room = StorageRoomMapper.ToModel(request);

        // A manager can only add rooms to their own location.
        if (!await _roomRepository.IsManagersLocationAsync(room.LocationId, managerId, ct))
        {
            throw new NotFoundException(
                "This location was not found among your active locations.");
        }

        if (room.OperatorId.HasValue &&
            !await _roomRepository.OperatorExistsAsync(room.OperatorId.Value, ct))
        {
            throw new NotFoundException(
                "The specified Operator does not exist or is not active.");
        }

        if (await _roomRepository.RoomNameExistsAsync(room.LocationId, room.RoomName, ct))
        {
            throw new ConflictException(
                "This location already has a room with this name.");
        }

        var createdRoom = await _roomRepository.CreateAsync(room, ct);

        return StorageRoomMapper.ToResponse(createdRoom);
    }
}
