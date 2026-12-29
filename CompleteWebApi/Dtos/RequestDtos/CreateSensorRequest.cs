using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;
/// <summary>
/// Data received when creating a sensor.
/// </summary>
public class CreateSensorRequest
{
    /// <summary>
    /// ID of the room where the sensor is installed. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? RoomId { get; set; }

    /// <summary>
    /// Sensor name. Required, maximum 100 characters.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string SensorName { get; set; } = string.Empty;

    /// <summary>
    /// Sensor type. Required: TEMPERATURE, HUMIDITY or COMBINED.
    /// </summary>
    [Required]
    [RegularExpression("^(TEMPERATURE|HUMIDITY|COMBINED)$")]
    public string SensorType { get; set; } = string.Empty;
}
