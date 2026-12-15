using Pacagroup.Ecommerce.Service.WebApi.Modules.GlobalException;

namespace Pacagroup.Ecommerce.Service.WebApi.Modules.Injection
{
    public static class InjectionExtensions
    {
        public static IServiceCollection AddInjectionAPI(this IServiceCollection services)
        {

            services.AddTransient<GlobalExceptionHandler>();
            
            return services;
        }
    }
}