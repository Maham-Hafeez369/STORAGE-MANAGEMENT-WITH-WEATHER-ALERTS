using CompleteWebApi.Models;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Dtos.RequestDtos;
using CompleteWebApi.Dtos.ResponseDtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using CompleteWebApi.Exceptions;
using CompleteWebApi.Mapping;

namespace CompleteWebApi.Services.Implementation;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken ct = default)
    {
        // 1. Find user by email.
        var user = await _userRepository.GetByEmailAsync(
            request.Email,
            ct);

        if (user == null)
        {
            _logger.LogWarning(
                "Login attempt failed because the user was not found.");

            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        // 2. Check whether account is active.
        if (!user.IsActive)
        {
            _logger.LogWarning(
                "Login attempt failed because user {UserId} is inactive.",
                user.UserId);

            throw new UnauthorizedException(
                "Your account  is inactive.");
        }

        // 3. Verify password.
        var passwordResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (passwordResult == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning(
                "Login attempt failed because the password was incorrect for user {UserId}.",
                user.UserId);

            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        // 4. Read JWT settings.
        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];
        var secretKey = _configuration["Jwt:Key"];
        var expiryMinutes = _configuration.GetValue<int>("Jwt:ExpiryMinutes");

        // 5. Validate JWT settings.
        if (string.IsNullOrWhiteSpace(issuer) ||
            string.IsNullOrWhiteSpace(audience) ||
            string.IsNullOrWhiteSpace(secretKey) ||
            expiryMinutes <= 0)
        {
            throw new InvalidOperationException(
                "JWT configuration is missing or invalid.");
        }

        // 6. Create signing credentials.

        // Decode the Base64 secret key retrieved from configuration
        // into its original 32 random bytes.

        byte[] keyBytes;

        try
        {
            keyBytes = Convert.FromBase64String(secretKey);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException(
                "JWT signing key must contain a valid Base64-encoded value.");
        }

        // Ensure the signing key is at least 256 bits (32 bytes).
        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "JWT signing key must be at least 256 bits.");
        }

        // Create a security key using the decoded configuration key.
        var securityKey = new SymmetricSecurityKey(keyBytes);

        // Specify the security key and HMAC-SHA256 algorithm
        // that will be used to sign the JWT.
        var signingCredentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        // Store the user's ID in the JWT.
        // 7. Create user claims.
        var claims = new List<Claim>
        {
            // Identify the user by their database ID.
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),

            // Store the user's email address.
            new Claim(ClaimTypes.Email, user.Email),

            // Store the user's role.
            new Claim(ClaimTypes.Role, user.RoleName)
        };

        // 8. Set token creation and expiration times.
        var now = DateTime.UtcNow;
        var expiresAt = now.AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: signingCredentials
        );

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        _logger.LogInformation(
            "User {UserId} successfully authenticated.",
            user.UserId);

        return AuthMapper.ToLoginResponse(user, tokenString, expiresAt);
    }
}
