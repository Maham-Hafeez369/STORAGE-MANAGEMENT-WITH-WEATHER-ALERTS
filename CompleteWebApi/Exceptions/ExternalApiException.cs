
namespace CompleteWebApi.Exceptions;

/// <summary>
/// Represents a failure when communicating with an external API.
/// </summary>
public class ExternalApiException : AppException
{
    public ExternalApiException(
        string message,
        int statusCode = 502)
        : base(statusCode, "External API Error", message)
    {
    }
}
