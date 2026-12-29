using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>
/// Data received when creating an user.
/// </summary>
public class CreateUserRequest
{
    /// <summary>
    /// Full name of the user. Required, maximum 100 characters.
    /// </summary>
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Email address. Required, valid format, maximum 150 characters.
    /// </summary>
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Plain password, sent over HTTPS. Required, 8 to 100 characters. The service hashes it.
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// ID of an existing role. Required.
    /// </summary>
    [Required]
    [Range(1, int.MaxValue)]
    public int? RoleId { get; set; }
}
