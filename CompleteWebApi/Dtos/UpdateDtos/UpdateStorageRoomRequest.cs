using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.UpdateDtos;

/// <summary>Update a room. The room cannot be moved to another location.</summary>
public class UpdateStorageRoomRequest
{
    /// <summary>Room name.</summary>
    [Required]
    [StringLength(100)]
    public string RoomName { get; set; } = string.Empty;

    /// <summary>Capacity in kg.</summary>
    [Required]
    [Range(typeof(decimal), "0.01", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? CapacityKg { get; set; }

    /// <summary>Capacity in cubic metres.</summary>
    [Required]
    [Range(typeof(decimal), "0.01", "9999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? CapacityM3 { get; set; }

    /// <summary>OPERATIONAL, MAINTENANCE or OUT_OF_SERVICE.</summary>
    [Required]
    [RegularExpression("^(OPERATIONAL|MAINTENANCE|OUT_OF_SERVICE)$")]
    public string OperationalStatus { get; set; } = string.Empty;
}
