
using CompleteWebApi.Models;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Mapping;

public static class RoomMapper
{
    public static StorageRoom ToModel(
        CreateStorageRoomRequest request) => new()
    {
        LocationId = request.LocationId!.Value,
        RoomName = request.RoomName.Trim(),
        CapacityKg = request.CapacityKg!.Value,
        CapacityM3 = request.CapacityM3!.Value,
        OccupiedKg = 0,
        OccupiedM3 = 0,
        OperationalStatus = "OPERATIONAL",
        IsActive = true,
        OperatorId = request.OperatorId
    };

    public static StorageRoomResponse ToResponse(
        StorageRoom room) => new()
    {
        RoomId = room.RoomId,
        LocationId = room.LocationId,
        RoomName = room.RoomName,
        CapacityKg = room.CapacityKg,
        CapacityM3 = room.CapacityM3,
        OccupiedKg = room.OccupiedKg,
        OccupiedM3 = room.OccupiedM3,
        OperationalStatus = room.OperationalStatus,
        IsActive = room.IsActive,
        OperatorId = room.OperatorId
    };
}
