using MassTransit;
using Microsoft.Extensions.Hosting;
using Pacagroup.Ecommerce.ConsoleApp.Consumer;


//Console.WriteLine("Hello, World!");

await Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumer<DiscountCreatedConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host("localhost", "/", h =>
                {
                    h.Username("guest");
                    h.Password("guest");
                });

                cfg.ConfigureEndpoints(context);
            });
        });
    })
    .Build()
    .RunAsync();
