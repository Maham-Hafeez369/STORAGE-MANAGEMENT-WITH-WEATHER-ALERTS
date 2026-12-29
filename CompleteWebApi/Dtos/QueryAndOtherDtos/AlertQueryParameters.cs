using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;
/// <summary>Filters for the alert list.</summary>
public class AlertQueryParameters : PagedQuery
{
    /// <summary>Only this room.</summary>
    public int? RoomId { get; set; }

    /// <summary>Only this location.</summary>
    public int? LocationId { get; set; }

    /// <summary>Severity.</summary>
    [RegularExpression("^(INFO|WARNING|CRITICAL)$")]
    public string? Severity { get; set; }

    /// <summary>State.</summary>
    [RegularExpression("^(OPEN|ACKNOWLEDGED|RESOLVED)$")]
    public string? CurrentState { get; set; }

    /// <summary>Start date and time, inclusive.</summary>
    public DateTime? From { get; set; }

    /// <summary>End date and time, inclusive.</summary>
    public DateTime? To { get; set; }
}
