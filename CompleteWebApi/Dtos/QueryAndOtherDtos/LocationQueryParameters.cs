using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;
/// <summary>Filters for the location list.</summary>
public class LocationQueryParameters : PagedQuery
{
    /// <summary>Part of the city name.</summary>
    [StringLength(100)]
    public string? Search { get; set; }

    /// <summary>Active or inactive.</summary>
    public bool? IsActive { get; set; }
}
