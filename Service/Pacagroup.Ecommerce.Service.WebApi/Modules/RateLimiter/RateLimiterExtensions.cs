using Microsoft.AspNetCore.RateLimiting;


namespace Pacagroup.Ecommerce.Service.WebApi.Modules.RateLimiter
{
    public static class RateLimiterExtensions
    {

        public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
        {
            var fixedWindowPolicy = "fixedWindow";

            services.AddRateLimiter(conf =>
            {
                conf.AddFixedWindowLimiter(policyName: fixedWindowPolicy, fw =>
                {
                   fw.PermitLimit = int.Parse(configuration["RateLimiting:PermitLimit"]!);
                   fw.Window = TimeSpan.FromSeconds(int.Parse(configuration["RateLimiting:Window"]!));
                   fw.QueueProcessingOrder = System.Threading.RateLimiting.QueueProcessingOrder.OldestFirst;
                   fw.QueueLimit = int.Parse(configuration["RateLimiting:QueueLimit"]!);
                });
                conf.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            return services;
        }
        
    }
}