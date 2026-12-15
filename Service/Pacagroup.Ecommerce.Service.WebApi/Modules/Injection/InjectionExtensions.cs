using Pacagroup.Ecommerce.Application.Interface.Presentation;
using Pacagroup.Ecommerce.Service.WebApi.Modules.GlobalException;
using Pacagroup.Ecommerce.Service.WebApi.Services;

namespace Pacagroup.Ecommerce.Service.WebApi.Modules.Injection
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionAPI(this IServiceCollection services)
        {

            services.AddTransient<GlobalExceptionHandler>();
            services.AddScoped<ICurrentUser, CurrentUser>();
            
            return services;
        }
    }
}