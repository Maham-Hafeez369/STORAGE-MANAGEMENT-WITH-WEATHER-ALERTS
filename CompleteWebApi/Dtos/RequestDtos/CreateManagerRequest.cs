
using System.ComponentModel.DataAnnotations;

namespace CompleteWebApi.Dtos.RequestDtos;

public class CreateManagerRequest
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;


    [Required]
    [Range(1, int.MaxValue)]
    public int LocationId { get; set; }
}
