using Application.Services.Email;
using Application.Services.Token;
using Application.Settings.Identity;
using Application.Settings.Jwt;
using Domain.Entities;
using Infrastructure.Persistance.Database;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Api;

public static class DependencyInjection
{
    public static IServiceCollection AddApiDependencies(this IServiceCollection services, IConfiguration appConfig)
    {
        // Config Settings
        var defaultConnection = appConfig.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        var jwt = appConfig.GetSection("JwtBearer").Get<JwtSettings>() ?? throw new InvalidOperationException("Configuration for 'JwtBearer' not found.");
        var identity = appConfig.GetSection("IdentityConfig").Get<IdentityAppSettings>() ?? throw new InvalidOperationException("Configuration for 'IdentityConfig' not found.");
              
        // Cors
        services.AddCors(options =>
        {
            options.AddPolicy("Frontend", policy =>
            {
                policy.AllowAnyHeader()
                    .AllowCredentials()
                    .AllowAnyMethod()
                    .WithOrigins("http://localhost:7000", "http://localhost:5000");
            });
        });

        // DbContext
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(defaultConnection));

        // Identity
        services.AddIdentityCore<AppUser>(config =>
        {
            // Sign-In Options
            config.SignIn.RequireConfirmedEmail = identity.SignInRequireConfirmedEmail;
            config.SignIn.RequireConfirmedPhoneNumber = identity.SigninRequireConfirmedPhoneNumber;
            // User Options
            config.User.RequireUniqueEmail = identity.UserRequireUniqueEmail;
            config.User.AllowedUserNameCharacters = identity.UserAllowedUserNameCharacters;
            // Lockout Options
            config.Lockout.AllowedForNewUsers = identity.LockoutAllowedForNewUsers;
            config.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(identity.LockoutDefaultLockoutTimeSpan);
            config.Lockout.MaxFailedAccessAttempts = identity.LockoutMaxFailedAccessAttempts;
            // User Claims
            config.ClaimsIdentity.UserNameClaimType = ClaimTypes.Name;
            config.ClaimsIdentity.UserIdClaimType = ClaimTypes.NameIdentifier;
            config.ClaimsIdentity.EmailClaimType = ClaimTypes.Email;
            // Password Options
            config.Password.RequiredUniqueChars = identity.PasswordRequiredUniqueCharacters;
            config.Password.RequireNonAlphanumeric = identity.PasswordRequireNonAlphanumericCharacters;
            config.Password.RequireUppercase = identity.PasswordRequireUppercase;
            config.Password.RequireLowercase = identity.PasswordRequireLowercase;
            config.Password.RequiredLength = identity.PasswordRequiredLength;
            config.Password.RequireDigit = identity.PasswordRequireDigit;
            // Identity Stores options
            config.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
        })
            .AddRoles<IdentityRole>()                       // Adds RoleManager and RoleStore
            .AddEntityFrameworkStores<AppDbContext>()       // Connects to your Database
            .AddSignInManager<SignInManager<AppUser>>()     // Adds SignInManager
            .AddDefaultTokenProviders();                    // Adds Token providers

        // Authorization
        services.AddAuthorization(p =>
        {
            p.AddPolicy("SuperAdmin", policy =>
            {
                policy.RequireRole("SuperAdmin");
                policy.RequireAuthenticatedUser();
                policy.RequireClaim(ClaimTypes.Role, "SuperAdmin");
            });

            p.AddPolicy("Admin", policy =>
            {
                policy.RequireRole("Admin");
                policy.RequireAuthenticatedUser();
                policy.RequireClaim(ClaimTypes.Role, "Admin");
            });

            p.AddPolicy("User", policy =>
            {
                policy.RequireRole("User");
                policy.RequireAuthenticatedUser();
                policy.RequireClaim(ClaimTypes.Role, "User");
            });
        });

        // Authentication
        services.AddAuthentication(config =>
        {
            config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            config.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
            config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(config =>
            {
                config.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = jwt.ValidateIssuer,
                    ValidateAudience = jwt.ValidateAudience,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = jwt.ValidateLifetime,
                    ValidateIssuerSigningKey = jwt.ValidateIssuerSigningKey,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.JwtSigningKey)),
                    ClockSkew = TimeSpan.Zero,
                    RequireAudience = jwt.RequireAudience,
                    RequireExpirationTime = jwt.RequireExpirationTime,
                    RequireSignedTokens = jwt.RequireSignedTokens,
                    RefreshBeforeValidation = jwt.RefreshBeforeValidation,
                };
            });

        // Email Services
        services.AddScoped<IEmailSenderService<AppUser>, EmailSenderService>();

        // Token Servies
        services.AddScoped<ITokenService, TokenService>();

        return services; 
    }
}
