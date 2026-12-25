namespace CompleteWebApi.Models;

/// <summary>One row of the <c>users</c> table: a person who can sign in.</summary>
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

    // Filled by a JOIN in the repository, not columns on this table.
    public string RoleName { get; set; } = string.Empty;
}
