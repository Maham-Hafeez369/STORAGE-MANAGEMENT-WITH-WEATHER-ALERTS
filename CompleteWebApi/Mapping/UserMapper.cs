
using CompleteWebApi.Models;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Mapping;

/// <summary>
/// Turns database user models into DTOs and back.
///
/// Written by hand so it is clear that database models and API DTOs
/// have different responsibilities and shapes.
/// </summary>
public static class UserMapper
{
    /// <summary>Database model to the public API response.</summary>
    public static UserResponse ToResponse(User user) => new()
    {
        UserId    = user.UserId,
        FullName  = user.FullName,
        Email     = user.Email,
        RoleId    = user.RoleId,
        IsActive  = user.IsActive,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };

    /// <summary>Incoming create request to a database model.</summary>
    public static User ToModel(
        CreateUserRequest request,
        string hashedPassword,
        int roleId) => new()
    {
        FullName     = request.FullName.Trim(),
        Email        = request.Email.Trim(),
        PasswordHash = hashedPassword,
        RoleId       = roleId,
        IsActive     = true
    };
}
