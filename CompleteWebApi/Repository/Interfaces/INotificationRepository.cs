
using CompleteWebApi.Models;

namespace CompleteWebApi.Repository.Interfaces;

/// <summary>
/// Defines database operations for weather notifications.
/// </summary>
public interface INotificationRepository
{
    /// <summary>
    /// Finds an active notification for a specific location,
    /// event type, and event scope.
    /// </summary>
    Task<Notification?> GetActiveAsync(
        int locationId,
        string eventType,
        string eventScope,
        CancellationToken ct = default);

    /// <summary>
    /// Creates a new weather notification in the database.
    /// </summary>
    Task<Notification> CreateAsync(
        Notification notification,
        CancellationToken ct = default);


    /// <summary>
    /// Deactivates an existing notification and records when the event ended.
    /// </summary>
    Task DeactivateAsync(
        int notificationId,
        CancellationToken ct = default);    
}
