using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Services.Interfaces;

public interface ILocationService
{
    Task<LocationResponse> CreateLocationAsync(
        CreateLocationRequest request,
        CancellationToken ct = default);
Task<IEnumerable<LocationResponse>> GetAllAsync(
    CancellationToken ct = default);
}