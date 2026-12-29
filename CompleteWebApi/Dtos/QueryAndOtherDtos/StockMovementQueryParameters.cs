using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;
/// <summary>Filters for movement history.</summary>
public class StockMovementQueryParameters : PagedQuery
{
    /// <summary>Only this product.</summary>
    public int? ProductId { get; set; }

    /// <summary>IN or OUT.</summary>
    [RegularExpression("^(IN|OUT)$")]
    public string? Direction { get; set; }

    /// <summary>Start date and time, inclusive.</summary>
    public DateTime? From { get; set; }

    /// <summary>End date and time, inclusive.</summary>
    public DateTime? To { get; set; }
}
