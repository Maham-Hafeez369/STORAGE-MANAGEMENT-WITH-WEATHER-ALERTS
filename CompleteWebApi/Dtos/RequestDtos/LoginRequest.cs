using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>Body of POST /api/auth/login.</summary>
public class LoginRequest
{
    /// <summary>Email address.</summary>
    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    /// <summary>Plain password, sent over HTTPS.</summary>
    [Required]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;
}
