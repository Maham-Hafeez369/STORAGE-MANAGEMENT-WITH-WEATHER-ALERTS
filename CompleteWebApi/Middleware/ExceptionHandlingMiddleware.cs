using CompleteWebApi.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CompleteWebApi.Middleware;

// Turns exceptions into HTTP responses.
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            // Our own errors already know their status code and title.
            await WriteAsync(context, ex.StatusCode, ex.Title, ex.Message);
        }
        catch (Exception ex)
        {
            // Unexpected errors: log them, but hide the details.
            _logger.LogError(ex, "Unhandled error");
            await WriteAsync(context, 500, "Server error", "Something went wrong.");
        }
    }

    private static Task WriteAsync(HttpContext context, int status, string title, string detail)
    {
        context.Response.StatusCode = status;

        return context.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = title, Detail = detail });
    }
}