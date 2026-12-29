using System.ComponentModel.DataAnnotations;
namespace CompleteWebApi.Dtos.RequestDtos;
/// <summary>Assign an operator to a room.</summary>
public class AssignOperatorRequest
{
    /// <summary>User ID of the operator. Null removes the operator.</summary>
    [Range(1, int.MaxValue)]
    public int? OperatorId { get; set; }
}
