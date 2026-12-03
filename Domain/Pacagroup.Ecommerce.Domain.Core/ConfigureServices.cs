using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Domain.Interface;

namespace Pacagroup.Ecommerce.Domain.Core
{
    public static class ConfigureServices
    {
        
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<ICustomerDomain, CustomerDomain>();

            return services;
        }

    }
}