using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;

/// <summary>Filters for the room list.</summary>
public class RoomQueryParameters : PagedQuery
{
    /// <summary>Part of the room name.</summary>
    [StringLength(100)]
    public string? Search { get; set; }

    /// <summary>Operational status.</summary>
    [RegularExpression("^(OPERATIONAL|MAINTENANCE|OUT_OF_SERVICE)$")]
    public string? OperationalStatus { get; set; }

    /// <summary>Active or inactive.</summary>
    public bool? IsActive { get; set; }

    /// <summary>Only this location.</summary>
    public int? LocationId { get; set; }
}
