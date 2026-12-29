/// <summary>Returned after a successful login.</summary>
namespace CompleteWebApi.Dtos.ResponseDtos;
public class LoginResponse
{
    /// <summary>JWT access token.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Expiry time in UTC.</summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>ID of the user.</summary>
    public int UserId { get; set; }

    /// <summary>Name to show in the frontend.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Administrator, LocationManager or RoomOperator.</summary>
    public string Role { get; set; } = string.Empty;
}
