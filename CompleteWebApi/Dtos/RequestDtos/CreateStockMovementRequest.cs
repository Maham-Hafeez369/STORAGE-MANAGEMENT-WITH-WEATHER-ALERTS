using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>
/// Data received when creating a stock movement.
/// </summary>
public class CreateStockMovementRequest
{
    /// <summary>
    /// ID of the product. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? ProductId { get; set; }

    /// <summary>
    /// ID of the room. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? RoomId { get; set; }

    /// <summary>
    /// Quantity moved. Required, greater than zero.
    /// </summary>
    [Required]
    [Range(typeof(decimal), "0.001", "999999999.999", ParseLimitsInInvariantCulture = true)]
    public decimal? Quantity { get; set; }

    /// <summary>
    /// Movement direction. Required, IN or OUT.
    /// </summary>
    [Required]
    [RegularExpression("^(IN|OUT)$")]
    public string Direction { get; set; } = string.Empty;

    /// <summary>
    /// When the stock moved. Optional; the service uses the current time if null.
    /// </summary>
    public DateTime? MovementDate { get; set; }
}
