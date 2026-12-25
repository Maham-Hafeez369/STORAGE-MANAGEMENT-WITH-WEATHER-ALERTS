using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.UpdateDtos;

/// <summary>Update a user. Role and password are changed separately.</summary>
public class UpdateUserRequest
{
    /// <summary>Full name.</summary>
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>Unique email.</summary>
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;
}
