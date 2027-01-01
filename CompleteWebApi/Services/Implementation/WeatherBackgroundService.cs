
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using CompleteWebApi.Mapping;
using CompleteWebApi.Models;

namespace CompleteWebApi.Services.Implementation;

/// <summary>
/// Automatically retrieves and processes weather information
/// for all active locations.
/// </summary>
public class WeatherBackgroundService : BackgroundService
{
    // Used to create a scope for resolving scoped services.
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly ILogger<WeatherBackgroundService> _logger;

    public WeatherBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<WeatherBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    /// <summary>
    /// Defines the work performed by the background service.
    /// </summary>
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
        "Weather background service has started.");
        // Keep repeating until the application shuts down.
        while (!stoppingToken.IsCancellationRequested)
        {
            // Create a temporary dependency-injection scope.
            using (var scope = _scopeFactory.CreateScope())
            {
                // Retrieve the location repository from this scope.
                var locationRepository = scope.ServiceProvider
                    .GetRequiredService<ILocationRepository>();

                // Retrieve the weather service from this scope.
                var weatherService = scope.ServiceProvider
                    .GetRequiredService<IWeatherService>();

                // Retrieve the weather reading repository from this scope.
                var weatherReadingRepository = scope.ServiceProvider
                    .GetRequiredService<IWeatherReadingRepository>();


                // Retrieve the weather notification service from this scope.
                var weatherNotificationService = scope.ServiceProvider
                    .GetRequiredService<IWeatherNotificationService>();    

                // Retrieve all active locations from the database.
                var locations = new List<Location>();

                try
                {
                    locations = (await locationRepository
                        .GetActiveLocationsAsync(stoppingToken)).ToList();
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to retrieve active locations.");

                    await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);

                    continue;
                }


                _logger.LogInformation(
                "Retrieved {LocationCount} active locations for weather monitoring.",
                locations.Count);    

                // Process each active location separately.
                foreach (var location in locations)
                {
                    try
                    {
                        // Retrieve current weather and the next 24 hours
                        // of forecast for this location.
                        var weatherData = await weatherService.GetWeatherAsync(
                            (double)location.Latitude,
                            (double)location.Longitude,
                            location.TimeZoneId,
                            stoppingToken);

                        // Convert current weather data into a WeatherReading model.
                        var currentReading = WeatherMapper.MapCurrentWeather(
                            weatherData.Current,
                            location.LocationId);

                        // Save the current weather reading in MySQL.
                        var savedReading = await weatherReadingRepository.CreateAsync(
                            currentReading,
                            stoppingToken);

                        // Check current weather and the next 24 hours of forecasts
                         // for ExtremeHeat, ExtremeCold, and Storm events.
                        await weatherNotificationService.ProcessWeatherAsync(
                                location,
                                savedReading,
                                weatherData.Forecasts,
                                stoppingToken);    
                    }
                    catch (OperationCanceledException)
                        when (stoppingToken.IsCancellationRequested)
                    {
                        // Stop processing when the application is shutting down.
                        throw;
                    }
                    catch (Exception ex)
                    {
                        // Log the error for this particular location.
                        _logger.LogError(
                            ex,
                            "Failed to retrieve or save weather for {CityName}.",
                            location.CityName);
                    }
                }
            }

            // Wait 30 minutes before starting the next weather check.
            await Task.Delay(
                TimeSpan.FromMinutes(30),
                stoppingToken);
        }
    }
}
