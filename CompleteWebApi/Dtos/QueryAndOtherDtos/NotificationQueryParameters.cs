using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;
/// <summary>Filters for notifications.</summary>
public class NotificationQueryParameters : PagedQuery
{
    /// <summary>Only this location.</summary>
    public int? LocationId { get; set; }

    /// <summary>Severity.</summary>
    [RegularExpression("^(INFO|WARNING|CRITICAL)$")]
    public string? Severity { get; set; }

    /// <summary>Start date and time, inclusive.</summary>
    public DateTime? From { get; set; }

    /// <summary>End date and time, inclusive.</summary>
    public DateTime? To { get; set; }
}
