using FuelDelivery.Application.DependencyInjection;
using FuelDelivery.Infrastructure.DependencyInjection;

namespace FuelDelivery.Api.Extensions
{
    public static class ApiServiceExtensions
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Application Layer
            services.AddApplication();
            services.AddHttpContextAccessor();
            // Infrastructure Layer
            services.AddInfrastructure(configuration);

            // API-specific features
            services.AddSwaggerWithJwt();
            services.AddApiRateLimiting();

            services.AddControllers();

            return services;
        }
    }
}
