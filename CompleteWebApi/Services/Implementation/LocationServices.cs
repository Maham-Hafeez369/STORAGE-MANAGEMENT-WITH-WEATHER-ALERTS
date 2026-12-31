using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Exceptions;
using CompleteWebApi.Mapping;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;

namespace CompleteWebApi.Services.Implementation;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _locationRepository;
    private readonly ILogger<LocationService> _logger;

    public LocationService(
        ILocationRepository locationRepository,
        ILogger<LocationService> logger)
    {
        _locationRepository = locationRepository;
        _logger = logger;
    }

    public async Task<LocationResponse> CreateLocationAsync(
        CreateLocationRequest request,
        CancellationToken ct = default)
    {
        // Validate manager only when an ID is provided.
        if (request.ManagerId.HasValue)
        {
            int managerId = request.ManagerId.Value;

            bool managerExists = await _locationRepository.ManagerExistsAsync(
                managerId,
                ct);

            if (!managerExists)
            {
                throw new NotFoundException(
                    "The specified Manager does not exist or is not active.");
            }

            bool alreadyAssigned = await _locationRepository.IsManagerAssignedAsync(
                managerId,
                ct);

            if (alreadyAssigned)
            {
                throw new ConflictException(
                    "This Manager is already assigned to another location.");
            }
        }

        var location = LocationMapper.ToModel(request);

        var createdLocation = await _locationRepository.CreateAsync(
            location,
            ct);

        _logger.LogInformation(
            "Location created successfully with ID {LocationId}.",
            createdLocation.LocationId);

        return LocationMapper.ToResponse(createdLocation);
    }


public async Task<IEnumerable<LocationResponse>> GetAllAsync(
    CancellationToken ct = default)
{
    // 1. Retrieve all locations from the repository.
    var locations = await _locationRepository.GetAllAsync(ct);

    // 2. Convert Location models into response DTOs.
    return locations.Select(LocationMapper.ToResponse).ToList();
}



}