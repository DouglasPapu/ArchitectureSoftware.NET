using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Domain.Entity;
using Pacagroup.Ecommerce.Persistence.Repositories;
using Pacagroup.Ecommerce.Persistence.Contexts;
using Pacagroup.Ecommerce.Application.Interface.Persistence;

namespace Pacagroup.Ecommerce.Infrastructure.Repository
{
    public static class ConfigureServices
    {

        public static IServiceCollection AddPersistenceServices(this IServiceCollection service)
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