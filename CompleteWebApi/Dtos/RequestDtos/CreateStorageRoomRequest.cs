using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>
/// Data received when creating a storage room.
/// </summary>
public class CreateStorageRoomRequest
{
    /// <summary>
    /// ID of the location that contains the room. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? LocationId { get; set; }

    /// <summary>
    /// Room name. Required, maximum 100 characters.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string RoomName { get; set; } = string.Empty;

    /// <summary>
    /// Capacity in kilograms. Required, greater than zero.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "0.01", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? CapacityKg { get; set; }

    /// <summary>
    /// Capacity in cubic metres. Required, greater than zero.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "0.01", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? CapacityM3 { get; set; }


    /// <summary>
/// ID of the operator assigned to this room. Optional.
/// </summary>
    [Range(1, int.MaxValue)]
    public int? OperatorId { get; set; }
}
