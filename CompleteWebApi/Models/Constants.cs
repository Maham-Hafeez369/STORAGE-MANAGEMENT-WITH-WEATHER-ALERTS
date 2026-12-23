namespace ShopApi.Models;

// The database stores these values as plain text (VARCHAR). Using constants
// instead of typing "IN" or "OPEN" everywhere means the compiler catches typos.

/// <summary>Allowed values of stock_movements.direction.</summary>
public static class Directions
{
    public const string In = "IN";
    public const string Out = "OUT";
}

/// <summary>Allowed values of weather_readings.reading_type.</summary>
public static class WeatherTypes
{
    public const string Observed = "OBSERVED";
    public const string Forecast = "FORECAST";
}

/// <summary>Allowed values of alerts.current_state.</summary>
public static class AlertStates
{
    public const string Open = "OPEN";
    public const string Acknowledged = "ACKNOWLEDGED";
    public const string Resolved = "RESOLVED";
}

/// <summary>Values used by severity columns (alerts, alert_rules, notifications).</summary>
public static class Severities
{
    public const string Info = "INFO";
    public const string Warning = "WARNING";
    public const string Critical = "CRITICAL";
}

/// <summary>Allowed values of storage_rooms.operational_status.</summary>
public static class RoomStatuses
{
    public const string Operational = "OPERATIONAL";
    public const string Maintenance = "MAINTENANCE";
    public const string OutOfService = "OUT_OF_SERVICE";
}

/// <summary>Values of roles.role_name.</summary>
public static class RoleNames
{
    public const string Administrator = "Administrator";
    public const string LocationManager = "LocationManager";
    public const string RoomOperator = "RoomOperator";
}
