using Pacagroup.Ecommerce.Application.Interface.Presentation;
using Pacagroup.Ecommerce.Service.WebApi.Modules.GlobalException;
using Pacagroup.Ecommerce.Service.WebApi.Services;
using Microsoft.AspNetCore.Http.Timeouts;

namespace Pacagroup.Ecommerce.Service.WebApi.Modules.Injection
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionAPI(this IServiceCollection services)
        {

            services.AddTransient<GlobalExceptionHandler>();
            services.AddScoped<ICurrentUser, CurrentUser>();

            services.AddRequestTimeouts(options =>
            {
                options.DefaultPolicy = 
                    new RequestTimeoutPolicy() { Timeout = TimeSpan.FromMilliseconds(1500) };
                options.AddPolicy("CustomPolicy", new RequestTimeoutPolicy { Timeout = TimeSpan.FromMilliseconds(2000) });
            });
            
            return services;
        }
    }
}