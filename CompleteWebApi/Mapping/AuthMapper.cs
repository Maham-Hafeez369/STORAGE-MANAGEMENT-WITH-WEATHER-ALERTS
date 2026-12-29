
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Models;

namespace CompleteWebApi.Mapping;

/// <summary>
/// Converts authentication-related models into response DTOs.
///
/// Written by hand so it is clear how the database user model
/// and the public API response have different shapes.
/// </summary>
public static class AuthMapper
{
    /// <summary>Database user model to the login API response.</summary>
    public static LoginResponse ToLoginResponse(
        User user,
        string token,
        DateTime expiresAt) => new()
    {
        Token     = token,
        ExpiresAt = expiresAt,
        UserId    = user.UserId,
        FullName  = user.FullName,
        Role      = user.RoleName
    };
}
