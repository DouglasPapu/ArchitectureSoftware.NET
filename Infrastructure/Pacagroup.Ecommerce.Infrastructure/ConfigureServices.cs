using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Application.Interface.Infrastructure;
using Pacagroup.Ecommerce.Infrastructure.EventBus;
using Pacagroup.Ecommerce.Infrastructure.EventBus.Options;
using Microsoft.Extensions.Options;
using SendGrid.Extensions.DependencyInjection;
using Pacagroup.Ecommerce.Infrastructure.Notification.Options;
using SendGrid;
using Pacagroup.Ecommerce.Infrastructure.Notification;
using Pacagroup.Ecommerce.Infrastructure.Services;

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


            //SendGrid 

            services.AddScoped<INotification, NotificationSendGrid>();

            //Todo esto recibe el nombre de patrón de control y se apoya en DI. Porque en lugar de que el cliente decide de que se está creando una instancia
            //la DI determina qué se devolverá
            services.ConfigureOptions<SendgridOptionsSetup>();

            // SendgridOptions? sendgridOptions = services.BuildServiceProvider()
            // .GetRequiredService<IOptions<SendgridOptions>>()
            // .Value;

            // services.AddSendGrid((option) =>
            // {
            //     option.ApiKey = sendgridOptions.Apikey;
            // });

            services.AddSendGrid((serviceProvider, sendGridOptions) =>
            {
                sendGridOptions.ApiKey = serviceProvider.GetRequiredService<IOptions<SendgridOptions>>().Value.Apikey;
            });


            services.AddScoped<IServiceBusService, ServiceBusService>();

            return services;
        }

    }
}