using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using CompleteWebApi.Exceptions;
using CompleteWebApi.Mapping;

namespace CompleteWebApi.Services.Implementation;

/// <summary>
/// Handles user-management business logic.
///
/// The service checks business rules, hashes passwords,
/// coordinates repository operations and returns response DTOs.
/// It does not execute SQL or handle HTTP responses.
/// </summary>
    public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILocationRepository _locationRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly ILogger<UserService> _logger;

    // Dependencies are provided through dependency injection.
    public UserService(
    IUserRepository userRepository,
    ILocationRepository locationRepository,
    IPasswordHasher<User> passwordHasher,
    ILogger<UserService> logger)
{
    _userRepository = userRepository;
    _locationRepository = locationRepository;
    _passwordHasher = passwordHasher;
    _logger = logger;
}


private async Task<User> PrepareUserAsync(
    string fullName,
    string email,
    string password,
    int roleId,
    CancellationToken ct)
{
    // Check for duplicate email.
    var existingUser = await _userRepository.GetByEmailAsync(
        email,
        ct);

    if (existingUser != null)
    {
        throw new ConflictException(
            "An account with this email already exists.");
    }

    // Hash password.
    string hashedPassword = _passwordHasher.HashPassword(
        null!,
        password);

    // Prepare user model.
    return new User
    {
        FullName = fullName.Trim(),
        Email = email.Trim(),
        PasswordHash = hashedPassword,
        RoleId = roleId,
        IsActive = true
    };
}





    /// <summary>
    /// Creates the first Administrator account.
    /// Prevents creation if an Administrator already exists.
    /// </summary>


    public async Task<UserResponse> CreateInitialAdminAsync(
        CreateUserRequest request,
        CancellationToken ct = default)
    {
        // Role ID 1 represents the Administrator role.
        const int administratorRoleId = 1;

        // Check whether an Administrator account already exists.
        bool adminExists = await _userRepository.ExistsByRoleIdAsync(
            administratorRoleId,
            ct);

        if (adminExists)
        {
            _logger.LogWarning(
                "Initial Administrator creation failed because an Administrator already exists.");

            throw new ConflictException(
                "An Administrator account already exists.");
        }
        // Check whether another account already uses this email.
        var existingUser = await _userRepository.GetByEmailAsync(
            request.Email,
            ct);

        if (existingUser != null)
        {
            _logger.LogWarning(
                "Initial Administrator creation failed because the email already exists.");

            throw new ConflictException(
                "An account with this email already exists.");
        }


        
        // Hash the password before storing it in the database.
        string hashedPassword = _passwordHasher.HashPassword(
            null!,
            request.Password);

        // Convert the creation request into a User database model.
        // The Administrator role ID is assigned instead of using the request role.
        var user = UserMapper.ToModel(
            request,
            hashedPassword,
            administratorRoleId);

        // Save the new Administrator and retrieve the created user.
        var createdUser = await _userRepository.CreateAsync(user, ct);

        _logger.LogInformation(
            "Initial Administrator account created with User ID {UserId}.",
            createdUser.UserId);

        // Convert the database model into the public API response.
        return UserMapper.ToResponse(createdUser);
    }

    /// <summary>
    /// Creates a new user account after checking that the email is not already registered.
    /// </summary>
    public async Task<UserResponse> CreateUserAsync(
        CreateUserRequest request,
        CancellationToken ct = default)
{
        // Check whether another account already uses this email.
        var existingUser = await _userRepository.GetByEmailAsync(
            request.Email,
            ct);


        if (request.RoleId == null ||
            request.RoleId < 2 ||
            request.RoleId > 3)
        {
            throw new BadRequestException("Invalid role ID.");
        }     

        if (existingUser != null)
        {
            _logger.LogWarning(
                "User creation failed because the email already exists.");

            throw new ConflictException(
                "An account with this email already exists.");
        }

       
           
         // Hash the password before storing it in the database.
        string hashedPassword = _passwordHasher.HashPassword(
            null!,
            request.Password);

        // Convert the creation request into a User database model.
        // The role ID comes from the request.
        var user = UserMapper.ToModel(
            request,
            hashedPassword,
            request.RoleId!.Value);


        // var createdUser = request.RoleId.Value switch
        // {
        //     2 => await _userRepository.CreateManagerAsync(user, ct),
        //     // 3 => await _userRepository.CreateOperatorAsync(user, ct),
        //     _ => throw new BadRequestException("Invalid role ID.")
        // };   
        var createdUser = await _userRepository.CreateAsync(user, ct); 

        // Save the new user and retrieve the created user.
        // var createdUser = await _userRepository.CreateAsync(user, ct);

        _logger.LogInformation(
            "User account created with User ID {UserId} and Role ID {RoleId}.",
            createdUser.UserId,
            createdUser.RoleId);

        // Convert the database model into the public API response.
        return UserMapper.ToResponse(createdUser);
}

public async Task<UserResponse> CreateManagerAsync(
    CreateManagerRequest request,
    CancellationToken ct = default)
{
    // 1. Validate the requested location.
    if (!await _locationRepository.LocationExistsAsync(request.LocationId, ct))
        throw new NotFoundException("Location not found.");

    if (!await _locationRepository.IsLocationActiveAsync(request.LocationId, ct))
        throw new ConflictException("The location is inactive.");

    if (await _locationRepository.IsLocationAssignedAsync(request.LocationId, ct))
        throw new ConflictException("The location already has a manager.");

    // 2. Prepare the manager as a user with role ID 2.
    var user = await PrepareUserAsync(
        request.FullName,
        request.Email,
        request.Password,
        2,
        ct);

    // 3. Create user, manager record, and location assignment
    //    inside one transaction.
    var createdUser = await _userRepository.CreateManagerAsync(
        user,
        request.LocationId,
        ct);

    // 4. Return response.
    return UserMapper.ToResponse(createdUser);
}
//     public async Task<UserResponse> CreateManagerAsync(
//     CreateManagerRequest request,
//     CancellationToken ct = default)
// {
//     const int managerRoleId = 2;

//     // 1. Check whether this email already exists.
//     var existingUser = await _userRepository.GetByEmailAsync(
//         request.Email,
//         ct);

//     if (existingUser != null)
//     {
//         _logger.LogWarning(
//             "Manager creation failed because the email already exists.");

//         throw new ConflictException(
//             "An account with this email already exists.");
//     }

//     // 2. Hash the manager's password.
//     string hashedPassword = _passwordHasher.HashPassword(
//         null!,
//         request.Password);

//     // 3. Convert the request into a User model.
//     // Role ID 2 is assigned internally.
//     var user = new User
//     {
//         FullName = request.FullName.Trim(),
//         Email = request.Email.Trim(),
//         PasswordHash = hashedPassword,
//         RoleId = managerRoleId,
//         IsActive = true
//     };

//     // 4. Create both User and Manager records transactionally.
//     var createdManager = await _userRepository.CreateManagerAsync(
//         user,
//         ct);

//     _logger.LogInformation(
//         "Manager created successfully with User ID {UserId}.",
//         createdManager.UserId);

//     // 5. Return the public response.
//     return UserMapper.ToResponse(createdManager);
// }

public async Task<IEnumerable<ManagerResponse>> GetAllManagersAsync(
    CancellationToken ct = default)
{
    var managers = await _userRepository.GetAllManagersAsync(ct);

    return managers.Select(manager => new ManagerResponse
    {
        ManagerId = manager.ManagerId,
        FullName = manager.FullName,
        Email = manager.Email,
        LocationId = manager.LocationId
    }).ToList();
}


}