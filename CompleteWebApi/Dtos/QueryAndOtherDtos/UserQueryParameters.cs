using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.QueryAndOtherDtos;
/// <summary>Filters for the user list.</summary>
public class UserQueryParameters : PagedQuery
{
    /// <summary>Part of name or email.</summary>
    [StringLength(100)]
    public string? Search { get; set; }

    /// <summary>Only this role.</summary>
    public int? RoleId { get; set; }

    /// <summary>Active or inactive.</summary>
    public bool? IsActive { get; set; }
}
