
using CompleteWebApi.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using Dapper;

namespace CompleteWebApi.Repository.Implementation;

/// <summary>
/// Handles database operations for weather notifications.
/// </summary>
public class NotificationRepository : INotificationRepository
{
    private readonly IDbConnectionFactory _factory;

    public NotificationRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// Finds an active notification for a specific location,
    /// event type, and event scope.
    /// </summary>
    public async Task<Notification?> GetActiveAsync(
        int locationId,
        string eventType,
        string eventScope,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                notification_id AS NotificationId,
                location_id AS LocationId,
                weather_reading_id AS WeatherReadingId,
                event_type AS EventType,
                event_scope AS EventScope,
                title AS Title,
                message AS Message,
                severity AS Severity,
                is_active AS IsActive,
                created_at AS CreatedAt,
                ended_at AS EndedAt
            FROM notifications
            WHERE location_id = @LocationId
              AND event_type = @EventType
              AND event_scope = @EventScope
              AND is_active = 1
            LIMIT 1;
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        return await db.QueryFirstOrDefaultAsync<Notification>(
            new CommandDefinition(
                sql,
                new
                {
                    LocationId = locationId,
                    EventType = eventType,
                    EventScope = eventScope
                },
                cancellationToken: ct));
    }

    /// <summary>
    /// Creates a new weather notification in the database.
    /// </summary>
    public async Task<Notification> CreateAsync(
        Notification notification,
        CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO notifications
                (
                    location_id,
                    weather_reading_id,
                    event_type,
                    event_scope,
                    title,
                    message,
                    severity,
                    is_active
                )
            VALUES
                (
                    @LocationId,
                    @WeatherReadingId,
                    @EventType,
                    @EventScope,
                    @Title,
                    @Message,
                    @Severity,
                    @IsActive
                );
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        await db.ExecuteAsync(
            new CommandDefinition(
                sql,
                notification,
                cancellationToken: ct));

        // Retrieve the ID generated automatically by MySQL.
        notification.NotificationId = await db.ExecuteScalarAsync<int>(
            new CommandDefinition(
                "SELECT LAST_INSERT_ID();",
                cancellationToken: ct));

        return notification;
    }
    /// <summary>
    /// Deactivates an existing notification and records when the event ended.
    /// </summary>
public async Task DeactivateAsync(
    int notificationId,
    CancellationToken ct = default)
{
    const string sql = """
        UPDATE notifications
        SET
            is_active = 0,
            ended_at = UTC_TIMESTAMP()
        WHERE notification_id = @NotificationId
          AND is_active = 1;
        """;

    using var db = await _factory.CreateOpenConnectionAsync(ct);

    await db.ExecuteAsync(
        new CommandDefinition(
            sql,
            new { NotificationId = notificationId },
            cancellationToken: ct));
}



    /// <summary>
    /// Retrieves all currently active weather notifications.
    /// </summary>
public async Task<IEnumerable<Notification>> GetAllActiveAsync(
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                n.notification_id AS NotificationId,
                n.location_id AS LocationId,
                l.city_name AS CityName,
                n.weather_reading_id AS WeatherReadingId,
                n.event_type AS EventType,
                n.event_scope AS EventScope,
                n.title AS Title,
                n.message AS Message,
                n.severity AS Severity,
                n.is_active AS IsActive,
                n.created_at AS CreatedAt,
                n.ended_at AS EndedAt
            FROM notifications n
            INNER JOIN locations l
                ON n.location_id = l.location_id
            WHERE n.is_active = 1
            ORDER BY n.created_at DESC;
            """;

        using var db = await _factory.CreateOpenConnectionAsync(ct);

        return await db.QueryAsync<Notification>(
            new CommandDefinition(
                sql,
                cancellationToken: ct));
    }
}
