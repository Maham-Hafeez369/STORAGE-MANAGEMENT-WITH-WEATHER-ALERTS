using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;
/// <summary>
/// Data received when creating a room requirement.
/// </summary>
public class CreateRoomRequirementRequest
{
    /// <summary>
    /// ID of the room. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? RoomId { get; set; }

    /// <summary>
    /// Minimum temperature in °C. Required.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "-999.99", "999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? MinTemperature { get; set; }

    /// <summary>
    /// Maximum temperature in °C. Required.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "-999.99", "999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? MaxTemperature { get; set; }

    /// <summary>
    /// Minimum humidity. Required, between 0 and 100 percent.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "0", "100")]
    public decimal? MinHumidity { get; set; }

    /// <summary>
    /// Maximum humidity. Required, between 0 and 100 percent.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "0", "100")]
    public decimal? MaxHumidity { get; set; }

    /// <summary>
    /// First date the requirement applies (date part only). Required.
    /// </summary>
    [Required]
    public DateTime? EffectiveFrom { get; set; }

    /// <summary>
    /// Last date it applies. Optional; null means no end date.
    /// </summary>
    public DateTime? EffectiveTo { get; set; }
}
