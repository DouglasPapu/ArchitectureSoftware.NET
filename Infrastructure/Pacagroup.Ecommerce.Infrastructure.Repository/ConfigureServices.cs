using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Domain.Entity;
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
            service.AddScoped<IUserRepository, UsersRepository>();
            service.AddScoped<ICategoryRepository, CategoryRepository>();

            service.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            service.AddScoped<IUnitOfWork, UnitOfWork>();

            return service;
        }
        
    }
}