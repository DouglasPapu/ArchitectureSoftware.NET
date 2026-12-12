using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Persistence.Repositories;
using Pacagroup.Ecommerce.Persistence.Contexts;
using Pacagroup.Ecommerce.Application.Interface.Persistence;
using Pacagroup.Ecommerce.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Pacagroup.Ecommerce.Infrastructure.Repository
{
    public static class ConfigureServices
    {

        public static IServiceCollection AddPersistenceServices(this IServiceCollection service, IConfiguration configuration)
        {
            service.AddSingleton<DapperContext>();
            service.AddScoped<AuditableEntitySaveChangesInterceptor>();

            service.AddDbContext<ApplicationDbContext>(options => {
                options.UseSqlServer(configuration.GetConnectionString("NorthwindConnection"), builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));           
            });

            service.AddScoped<ICustomerRepository, CustomerRepository>();
            service.AddScoped<IUserRepository, UsersRepository>();
            service.AddScoped<ICategoryRepository, CategoryRepository>();
            service.AddScoped<IDiscountRepository, DiscountRepository>();

            service.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            service.AddScoped<IUnitOfWork, UnitOfWork>();

            return service;
        }
        
    }
}