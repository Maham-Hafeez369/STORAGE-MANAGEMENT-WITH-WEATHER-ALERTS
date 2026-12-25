using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.UpdateDtos;

/// <summary>Update a product.</summary>
public class UpdateProductRequest
{
    /// <summary>Unique product name.</summary>
    [Required]
    [StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Unit of measure.</summary>
    [Required]
    [StringLength(20)]
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>Weight of one unit in kg.</summary>
    [Required]
    [Range(typeof(decimal), "0.001", "9999999.999", ParseLimitsInInvariantCulture = true)]
    public decimal? UnitWeightKg { get; set; }

    /// <summary>Volume of one unit in m³.</summary>
    [Required]
    [Range(typeof(decimal), "0.0001", "999999.9999", ParseLimitsInInvariantCulture = true)]
    public decimal? UnitVolumeM3 { get; set; }

    /// <summary>Minimum temperature in °C.</summary>
    [Required]
    [Range(typeof(decimal), "-50", "100")]
    public decimal? MinTemperature { get; set; }

    /// <summary>Maximum temperature in °C.</summary>
    [Required]
    [Range(typeof(decimal), "-50", "100")]
    public decimal? MaxTemperature { get; set; }

    /// <summary>Minimum humidity percent.</summary>
    [Required]
    [Range(typeof(decimal), "0", "100")]
    public decimal? MinHumidity { get; set; }

    /// <summary>Maximum humidity percent.</summary>
    [Required]
    [Range(typeof(decimal), "0", "100")]
    public decimal? MaxHumidity { get; set; }
}
