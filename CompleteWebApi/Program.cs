using Dapper;
using CompleteWebApi.Data;
using CompleteWebApi.Models;
using CompleteWebApi.Dtos.RequestDtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Repository.Implementation;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Services.Implementation;
using CompleteWebApi.Services;
using CompleteWebApi.Repository;
using Microsoft.OpenApi;
using CompleteWebApi.Services.Implementation.WeatherEvents;
var builder = WebApplication.CreateBuilder(args);

// Configure Dapper column-to-property mapping
DefaultTypeMap.MatchNamesWithUnderscores = true;

// Register services
builder.Services.AddEndpointsApiExplorer();
// Configure Swagger to support JWT Bearer authentication.
builder.Services.AddSwaggerGen(options =>
{
    // Define the Bearer authentication scheme.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,

        // Explain how to provide the JWT in Swagger.
        Description = "Enter your JWT token."
    });

    // Tell Swagger to include the Bearer token in requests.
    // The empty scope list is correct for JWT Bearer authentication.
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddControllers();
builder.Services.AddScoped<IDbConnectionFactory, MySqlConnectionFactory>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddHttpClient<IWeatherService, WeatherService>();
builder.Services.AddScoped<IWeatherReadingRepository, WeatherReadingRepository>();
// Runs automatic weather monitoring in the background.
builder.Services.AddHostedService<WeatherBackgroundService>();
builder.Services.AddScoped<IWeatherEventChecker, ExtremeHeatEventChecker>();
builder.Services.AddScoped<IWeatherEventChecker, ExtremeColdEventChecker>();
builder.Services.AddScoped<IWeatherEventChecker, StormEventChecker>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
// Register the service that coordinates weather event detection
// and manages the creation and deactivation of notifications.
builder.Services.AddScoped<IWeatherNotificationService, WeatherNotificationService>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();
builder.Services.AddScoped<IRoomService, RoomService>();


// Read JWT settings from application configuration.
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

// Read the same signing key from application configuration.
var jwtSecretKey = builder.Configuration["Jwt:Key"];
// Read the token expiration duration from configuration.
var jwtExpiryMinutes = builder.Configuration.GetValue<int>("Jwt:ExpiryMinutes");

// Check that all required JWT settings are configured.
if (string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience) ||
    string.IsNullOrWhiteSpace(jwtSecretKey) ||
    jwtExpiryMinutes <= 0)
{
    throw new InvalidOperationException(
        "JWT configuration is missing or invalid. Check Issuer, Audience, Key, and ExpiryMinutes.");
}

// Convert the Base64 signing key into bytes.
byte[] keyBytes;

try
{
    keyBytes = Convert.FromBase64String(jwtSecretKey);
}
catch (FormatException)
{
    throw new InvalidOperationException(
        "Jwt:Key must contain a valid Base64-encoded value.");
}

// Ensure the signing key contains at least 32 bytes (256 bits).
if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key must contain at least 32 bytes (256 bits).");
}
// Create the key used for validation.
var securityKey = new SymmetricSecurityKey(keyBytes);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero, // Reject tokens immediately after expiration.
            // Enable signature validation.
            ValidateIssuerSigningKey = true,
            // Supply the trusted key for signature verification.
            IssuerSigningKey = securityKey,

            RoleClaimType = ClaimTypes.Role
        };
    });



var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
