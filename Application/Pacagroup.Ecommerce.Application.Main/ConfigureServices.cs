using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Application.Interface;
using System.Reflection;

namespace Pacagroup.Ecommerce.Application.Main
{
    public static class ConfigureServices
    {

        public static IServiceCollection AddApplicationServices(IServiceCollection services)
        {
            services.AddScoped<ICustomerApplication, CustomerApplication>();
            services.AddAutoMapper(cfg => {}, Assembly.GetExecutingAssembly());

            return services;
        }


    }
}