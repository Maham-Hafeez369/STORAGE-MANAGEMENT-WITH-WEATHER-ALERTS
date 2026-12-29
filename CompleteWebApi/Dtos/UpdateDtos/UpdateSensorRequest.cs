using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.UpdateDtos;

/// <summary>Update a sensor.</summary>
public class UpdateSensorRequest
{
    /// <summary>Sensor name.</summary>
    [Required]
    [StringLength(100)]
    public string SensorName { get; set; } = string.Empty;

    /// <summary>ACTIVE, INACTIVE or FAULTY.</summary>
    [Required]
    [RegularExpression("^(ACTIVE|INACTIVE|FAULTY)$")]
    public string Status { get; set; } = string.Empty;
}
