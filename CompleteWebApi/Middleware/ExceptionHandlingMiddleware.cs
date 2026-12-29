using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using CompleteWebApi.Exceptions;

namespace CompleteWebApi.Middleware;

/// <summary>
/// Middleware that catches unhandled exceptions and converts them
/// into appropriate HTTP error responses.
///
/// This keeps exception handling in one place instead of writing
/// try-catch blocks inside every controller.
///
/// It also prevents unexpected internal errors, such as database
/// details and stack traces, from being exposed to API clients.
/// </summary>
public class ExceptionHandlingMiddleware
{
        // Stores the next middleware component in the HTTP request pipeline.
    private readonly RequestDelegate _next;

    // Used to record warning, information, and error messages.
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    // Provides information about the current application environment,
    // such as Development or Production.
    private readonly IHostEnvironment _environment;
        // Constructor receives the required middleware dependencies.
    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        // Store the next middleware component.
        _next = next;

        // Store the logger for recording exception information.
        _logger = logger;

        // Store the current application environment.
        _environment = environment;
    }


        // Handles each incoming HTTP request and catches exceptions
    // that occur in the remaining middleware pipeline.
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // Pass the request to the next middleware component.
            await _next(context);
        }
                catch (AppException ex)
        {
            // Expected application errors are logged as warnings.
            _logger.LogWarning("{Title}: {Message}", ex.Title, ex.Message);

            // Return the HTTP status code, title, and message
            // defined in the custom exception.
            await WriteProblemAsync(
                context,
                ex.StatusCode,
                ex.Title,
                ex.Message);
        }
                catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            // The client cancelled the request or closed the connection.
            // Log this as information instead of treating it as an error.
            _logger.LogInformation("Request cancelled by the client.");
        }
                catch (Exception ex)
        {
            // Log the complete exception details on the server.
            _logger.LogError(
                ex,
                "Unhandled exception on {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            // Show detailed error information during development.
            // Hide internal details when running in production.
            var detail = _environment.IsDevelopment()
                ? ex.ToString()
                : "An unexpected error occurred.";

            // Return a 500 Internal Server Error response.
            await WriteProblemAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Server error",
                detail);
        }

    }
        // Creates and sends a standardized HTTP error response.
    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail)
    {
        // If the response has already started, we cannot change
        // its status code or headers.
        if (context.Response.HasStarted)
            return;

        // Create a standard Problem Details response.
        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path,
            Type = $"https://httpstatuses.io/{statusCode}"
        };
                // Add the correlation ID so the error can be traced
        // back to its corresponding server log.
        problem.Extensions["traceId"] = context.TraceIdentifier;

        // Clear any existing response content and headers.
        context.Response.Clear();

        // Set the HTTP status code.
        context.Response.StatusCode = statusCode;

        // Tell the client that the response contains Problem Details JSON.
        context.Response.ContentType = "application/problem+json";

        // Convert the Problem Details object into JSON and send it.
        await context.Response.WriteAsync(
            JsonSerializer.Serialize(
                problem,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
    }
    
}