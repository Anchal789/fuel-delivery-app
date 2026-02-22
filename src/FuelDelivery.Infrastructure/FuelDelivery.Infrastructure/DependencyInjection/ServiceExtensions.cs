using FuelDelivery.Application.Config;
using FuelDelivery.Application.Interfaces.IRepositories;
using FuelDelivery.Application.Interfaces.IRepositories.AuthRepositories;
using FuelDelivery.Application.Interfaces.IServices.IAuthServices;
using FuelDelivery.Application.Services.AuthServices;
using FuelDelivery.Domain.Entities;
using FuelDelivery.Infrastructure.Data;
using FuelDelivery.Infrastructure.Repositories;
using FuelDelivery.Infrastructure.Repositories.AuthRepositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity; // Only for PasswordHasher
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FuelDelivery.Infrastructure.DependencyInjection;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ==========================================================
        // 1️⃣ Database (Dapper)
        // ==========================================================
        services.AddScoped<IConnectionFactory, SqlConnectionFactory>();

        // ==========================================================
        // 2️⃣ Repositories
        // ==========================================================
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IOtpRepository, OtpRepository>();

        // ==========================================================
        // 3️⃣ Password Hasher (No Identity System)
        // ==========================================================
        services.AddScoped<IPasswordHasher<ApplicationUser>,
                           PasswordHasher<ApplicationUser>>();

        // ==========================================================
        // 4️⃣ Email Service
        // ==========================================================
        services.AddScoped<IEmailService, EmailService>();
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        // ==========================================================
        // 5️⃣ JWT Configuration
        // ==========================================================
        services.Configure<JwtSettings>(
            configuration.GetSection("Jwt"));

        var jwtOptions = configuration
            .GetSection("Jwt")
            .Get<JwtSettings>()
            ?? throw new InvalidOperationException("JWT configuration missing.");

        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtOptions.SecretKey));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme =
                JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme =
                JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters =
                new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = signingKey,
                    ClockSkew = TimeSpan.Zero
                };
        });

        return services;
    }
}