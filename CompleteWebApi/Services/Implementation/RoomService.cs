
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Mapping;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Exceptions;

namespace CompleteWebApi.Services;

public class RoomService : IRoomService
{
    private readonly IRoomRepository _roomRepository;
    private readonly ILocationRepository _locationRepository;

    public RoomService(
        IRoomRepository roomRepository,
        ILocationRepository locationRepository)
    {
        _roomRepository = roomRepository;
        _locationRepository = locationRepository;
    }

    public async Task<StorageRoomResponse> CreateAsync(
        CreateStorageRoomRequest request,
        CancellationToken ct = default)
    {
        // 1. Check whether the location exists.
        if (!await _locationRepository.LocationExistsAsync(
            request.LocationId!.Value, ct))
        {
            throw new NotFoundException("Location not found.");
        }

        // 2. Check whether the location is active.
        if (!await _locationRepository.IsLocationActiveAsync(
            request.LocationId.Value, ct))
        {
            throw new ConflictException(
                "Cannot create a room in an inactive location.");
        }

        // 3. Check for duplicate room name within the location.
        var roomName = request.RoomName.Trim();

        if (await _roomRepository.RoomNameExistsAsync(
            request.LocationId.Value, roomName, ct))
        {
            throw new ConflictException(
                "A room with this name already exists at this location.");
        }

        // 4. Validate optional operator assignment.
        if (request.OperatorId.HasValue)
        {
            if (!await _roomRepository.OperatorExistsAsync(
                request.OperatorId.Value, ct))
            {
                throw new NotFoundException(
                    "The specified operator does not exist, is inactive, or is not a RoomOperator.");
            }
        }

        // 5. Convert request DTO into model.
        var room = RoomMapper.ToModel(request);

        // 6. Insert room into database.
        var createdRoom = await _roomRepository.CreateAsync(room, ct);

        // 7. Convert model into response DTO.
        return RoomMapper.ToResponse(createdRoom);
    }
}
