using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;
/// <summary>
/// Data received when creating a product.
/// </summary>
public class CreateProductRequest
{
    /// <summary>
    /// Product name. Required, maximum 100 characters.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

        /// <summary>
    /// Unit used to measure the product, e.g. Bag, Box or Carton.
    /// </summary>
    [Required]
    [StringLength(50)]
    public string UnitOfMeasure { get; set; } = string.Empty;






    /// <summary>
    /// Weight of one unit in kg. Required, greater than zero.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "0.001", "9999999.999", ParseLimitsInInvariantCulture = true)]
    public decimal? UnitWeightKg { get; set; }

    /// <summary>
    /// Volume of one unit in m³. Required, greater than zero.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "0.0001", "999999.9999", ParseLimitsInInvariantCulture = true)]
    public decimal? UnitVolumeM3 { get; set; }

    /// <summary>
    /// Minimum temperature in °C. Required.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "-50", "100")]
    public decimal? MinTemperature { get; set; }

    /// <summary>
    /// Maximum temperature in °C. Required.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "-50", "100")]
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
}
