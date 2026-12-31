namespace CompleteWebApi.Models;

/// <summary>One row of the <c>manager</c> table: a user who is allowed to manage locations.</summary>
public class Manager
{
    public int ManagerId { get; set; }

    // Filled by a JOIN in the repository, not columns on this table.
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public int LocationId { get; set; }
}
