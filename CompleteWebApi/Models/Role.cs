namespace CompleteWebApi.Models;

/// <summary>One row of the <c>roles</c> table: a user role (Administrator, LocationManager, RoomOperator).</summary>
public class Role
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
