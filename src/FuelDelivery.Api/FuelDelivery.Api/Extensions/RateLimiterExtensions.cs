using Microsoft.AspNetCore.RateLimiting;

namespace FuelDelivery.Api.Extensions
{
    public static class RateLimiterExtensions
    {
        public static IServiceCollection AddApiRateLimiting(
            this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("login", limiter =>
                {
                    limiter.PermitLimit = 10;
                    limiter.Window = TimeSpan.FromMinutes(1);
                    limiter.QueueLimit = 0;
                    limiter.QueueProcessingOrder =
                        System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
                });

                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;
            });

            return services;
        }
    }
}
