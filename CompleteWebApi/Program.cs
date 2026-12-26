using Dapper;
using CompleteWebApi.Data;
using CompleteWebApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using CompleteWebApi.Repository.Interfaces;
using CompleteWebApi.Repository.Implementation;
using CompleteWebApi.Services.Interfaces;
using CompleteWebApi.Services.Implementation;
using Microsoft.OpenApi;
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



var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];
var jwtSecretKey = builder.Configuration["Jwt:Key"];
var keyBytes = Convert.FromBase64String(jwtSecretKey!);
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

            ValidateIssuerSigningKey = true,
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
