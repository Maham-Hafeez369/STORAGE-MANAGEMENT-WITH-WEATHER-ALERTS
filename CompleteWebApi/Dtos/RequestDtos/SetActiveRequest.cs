using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;
/// <summary>Activate or deactivate a record.</summary>
public class SetActiveRequest
{
    /// <summary>True to activate, false to deactivate.</summary>
    [Required]
    public bool? IsActive { get; set; }
}
