using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Application.Interface.Infrastructure;
using Pacagroup.Ecommerce.Infrastructure.EventBus;
using Pacagroup.Ecommerce.Infrastructure.EventBus.Options;
using Microsoft.Extensions.Options;

namespace Pacagroup.Ecommerce.Infrastructure
{
    public static class ConfigureServices
    {
        
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.ConfigureOptions<RabbitMQOptionsSetup>();
            services.AddScoped<IEventBus, EventBusRabbitMQ>();

            services.AddMassTransit(conf =>
            {
                conf.UsingRabbitMq((context, cfg) =>
                {

                //    RabbitMQOptions? opt = services.BuildServiceProvider()
                //    .GetRequiredService<IOptions<RabbitMQOptions>>()
                //    .Value;

                   RabbitMQOptions? opt = context
                   .GetRequiredService<IOptions<RabbitMQOptions>>()
                   .Value;

                   cfg.Host(opt.HostName, opt.VirtualHost, h =>
                   {
                      h.Username(opt.UserName);
                      h.Password(opt.Password); 
                   });
                   cfg.ConfigureEndpoints(context);
                });
            });


            return services;
        }

    }
}