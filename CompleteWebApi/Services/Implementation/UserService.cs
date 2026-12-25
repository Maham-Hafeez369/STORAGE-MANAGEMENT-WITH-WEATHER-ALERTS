using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Exceptions;

namespace CompleteWebApi.Services.Implementation;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }
    
    
    public async Task<UserResponse> CreateInitialAdminAsync(
    CreateUserRequest request,
    CancellationToken ct = default)
    {
    const int administratorRoleId = 1;

    bool adminExists = await _userRepository.ExistsByRoleIdAsync(
        administratorRoleId,
        ct);

    if (adminExists)
    {
        throw new ConflictException(
            "An Administrator account already exists.");
    }

    string hashedPassword = _passwordHasher.HashPassword(
        null!,
        request.Password);

    var user = new User
    {
        FullName = request.FullName,
        Email = request.Email,
        PasswordHash = hashedPassword,
        RoleId = administratorRoleId,
        IsActive = true
    };

    var createdUser = await _userRepository.CreateAsync(user, ct);

    return new UserResponse
    {
        UserId = createdUser.UserId,
        FullName = createdUser.FullName,
        Email = createdUser.Email,
        RoleId = createdUser.RoleId,
        IsActive = createdUser.IsActive,
        CreatedAt = createdUser.CreatedAt,
        UpdatedAt = createdUser.UpdatedAt
    };
    }

    public async Task<UserResponse> CreateUserAsync(
    CreateUserRequest request,
    CancellationToken ct = default)
    {
    var existingUser = await _userRepository.GetByEmailAsync(
        request.Email,
        ct);

    if (existingUser != null)
    {
        throw new ConflictException(
            "An account with this email already exists.");
    }

    string hashedPassword = _passwordHasher.HashPassword(
        null!,
        request.Password);

    var user = new User
    {
        FullName = request.FullName,
        Email = request.Email,
        PasswordHash = hashedPassword,
        RoleId = request.RoleId!.Value,
        IsActive = true
    };

    var createdUser = await _userRepository.CreateAsync(user, ct);

    return new UserResponse
    {
        UserId = createdUser.UserId,
        FullName = createdUser.FullName,
        Email = createdUser.Email,
        RoleId = createdUser.RoleId,
        IsActive = createdUser.IsActive,
        CreatedAt = createdUser.CreatedAt,
        UpdatedAt = createdUser.UpdatedAt
    };


    }


    

}