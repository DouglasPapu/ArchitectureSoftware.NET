using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Domain.Interface;

namespace Pacagroup.Ecommerce.Domain.Core
{
    public static class ConfigureServices
    {
        
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            services.AddScoped<ICustomerDomain, CustomerDomain>();
            services.AddScoped<IUserDomain, UserDomain>();
            services.AddScoped<ICategoryDomain, CategoryDomain>();

            return services;
        }

    }
}