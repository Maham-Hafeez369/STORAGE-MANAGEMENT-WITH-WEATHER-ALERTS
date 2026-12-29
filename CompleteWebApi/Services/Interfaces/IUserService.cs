using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;

namespace CompleteWebApi.Services.Interfaces;

public interface IUserService
{
    Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken ct = default);

    Task<UserResponse> CreateInitialAdminAsync(
        CreateUserRequest request,
        CancellationToken ct = default);
}