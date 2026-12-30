using CompleteWebApi.Models;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Mapping;

public static class LocationMapper
{
    public static Location ToModel(CreateLocationRequest request) => new()
    {
        CityName = request.CityName.Trim(),
        Country = request.Country.Trim(),
        Latitude = request.Latitude!.Value,
        Longitude = request.Longitude!.Value,
        TimeZoneId = request.TimeZoneId.Trim(),
        ProviderPlaceId = request.ProviderPlaceId?.Trim(),
        ManagerId = request.ManagerId,
        IsActive = true
    };

    public static LocationResponse ToResponse(Location location) => new()
    {
        LocationId = location.LocationId,
        CityName = location.CityName,
        Country = location.Country,
        Latitude = location.Latitude,
        Longitude = location.Longitude,
        TimeZoneId = location.TimeZoneId,
        ProviderPlaceId = location.ProviderPlaceId,
        ManagerId = location.ManagerId,
        ManagerName = location.ManagerName,
        IsActive = location.IsActive
    };
}