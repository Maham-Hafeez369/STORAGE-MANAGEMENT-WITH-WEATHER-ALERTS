using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;

/// <summary>Assign a manager to a location.</summary>
public class AssignManagerRequest
{
    /// <summary>User ID of the manager. Null removes the manager.</summary>
    [Range(1, int.MaxValue)]
    public int? ManagerId { get; set; }
}
