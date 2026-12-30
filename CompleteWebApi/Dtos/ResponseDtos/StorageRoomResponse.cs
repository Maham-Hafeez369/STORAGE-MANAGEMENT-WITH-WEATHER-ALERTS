
namespace CompleteWebApi.Dtos.ResponseDtos;

/// <summary>
/// Data returned when a storage room is created or retrieved.
/// </summary>
public class StorageRoomResponse
{
    /// <summary>
    /// Unique ID of the room.
    /// </summary>
    public int RoomId { get; set; }

    /// <summary>
    /// ID of the location containing this room.
    /// </summary>
    public int LocationId { get; set; }

    /// <summary>
    /// Name of the storage room.
    /// </summary>
    public string RoomName { get; set; } = string.Empty;

    /// <summary>
    /// Maximum weight capacity in kilograms.
    /// </summary>
    public decimal CapacityKg { get; set; }

    /// <summary>
    /// Maximum volume capacity in cubic metres.
    /// </summary>
    public decimal CapacityM3 { get; set; }

    /// <summary>
    /// Currently occupied weight in kilograms.
    /// </summary>
    public decimal OccupiedKg { get; set; }

    /// <summary>
    /// Currently occupied volume in cubic metres.
    /// </summary>
    public decimal OccupiedM3 { get; set; }

    /// <summary>
    /// Current operational status of the room.
    /// </summary>
    public string OperationalStatus { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether the room is active.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// ID of the assigned operator, if any.
    /// </summary>
    public int? OperatorId { get; set; }
}
