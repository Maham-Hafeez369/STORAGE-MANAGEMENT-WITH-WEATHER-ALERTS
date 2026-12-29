using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;
/// <summary>
/// Data received when creating a sensor reading.
/// </summary>
public class CreateSensorReadingRequest
{
    /// <summary>
    /// ID of the sensor that took the reading. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? SensorId { get; set; }

    /// <summary>
    /// Temperature in °C, between -50 and 100. Null for a humidity sensor.
    /// </summary>
    [Range(typeof(decimal), "-50", "100")]
    public decimal? Temperature { get; set; }

    /// <summary>
    /// Humidity, between 0 and 100 percent. Null for a temperature sensor.
    /// </summary>
    [Range(typeof(decimal), "0", "100")]
    public decimal? Humidity { get; set; }

    /// <summary>
    /// When the sensor measured the values. Required.
    /// </summary>
    [Required]
    public DateTime? MeasuredAt { get; set; }
}
