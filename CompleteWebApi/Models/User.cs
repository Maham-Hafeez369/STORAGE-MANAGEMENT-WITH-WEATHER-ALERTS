namespace ShopApi.Models;

/// <summary>
/// One row of the <c>users</c> table, plus the joined role name.
/// PasswordHash is a BCrypt hash and must never be sent back to the client.
/// </summary>
public class User
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    /// <summary>Filled by the JOIN in the repository, not a column on users.</summary>
    public string RoleName { get; set; } = string.Empty;
}
