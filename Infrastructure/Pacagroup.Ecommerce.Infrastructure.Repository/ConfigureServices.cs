using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Infrastructure.Data;
using Pacagroup.Ecommerce.Infrastructure.Interface;

namespace Pacagroup.Ecommerce.Infrastructure.Repository
{
    public static class ConfigureServices
    {

        public static IServiceCollection AddInfrastructureServices(this IServiceCollection service)
        {
            service.AddSingleton<DapperContext>();
            service.AddScoped<ICustomerRepository, CustomerRepository>();
            service.AddScoped<IUnitOfWork, UnitOfWork>();

            return service;
        }
        
    }
}