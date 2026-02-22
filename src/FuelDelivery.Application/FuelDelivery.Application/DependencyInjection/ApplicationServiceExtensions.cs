// FuelDelivery.Application/DependencyInjection/ApplicationServiceExtensions.cs
using FluentValidation;
using FuelDelivery.Application.Interfaces.IServices.IAuthServices;
using FuelDelivery.Application.Services.AuthServices;
using FuelDelivery.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace FuelDelivery.Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IOtpService, OtpService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            // After Identity registration


            services.AddAutoMapper(typeof(ApplicationServiceExtensions).Assembly);
            services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

            return services;
        }
    }
}