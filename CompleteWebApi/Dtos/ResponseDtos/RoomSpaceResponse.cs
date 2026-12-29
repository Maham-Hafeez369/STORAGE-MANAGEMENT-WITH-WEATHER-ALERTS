/// <summary>Space used and free in a room.</summary>
namespace CompleteWebApi.Dtos.ResponseDtos;
public class RoomSpaceResponse
{
    /// <summary>ID of the room.</summary>
    public int RoomId { get; set; }

    /// <summary>Total kg.</summary>
    public decimal CapacityKg { get; set; }

    /// <summary>Used kg.</summary>
    public decimal OccupiedKg { get; set; }

    /// <summary>Free kg.</summary>
    public decimal AvailableKg { get; set; }

    /// <summary>Total m³.</summary>
    public decimal CapacityM3 { get; set; }

    /// <summary>Used m³.</summary>
    public decimal OccupiedM3 { get; set; }

    /// <summary>Free m³.</summary>
    public decimal AvailableM3 { get; set; }
}
