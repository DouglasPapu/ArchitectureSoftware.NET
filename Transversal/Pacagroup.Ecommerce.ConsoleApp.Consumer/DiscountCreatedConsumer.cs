using System.Text.Json;
using MassTransit;


using Pacagroup.Ecommerce.Domain.Events;

namespace Pacagroup.Ecommerce.ConsoleApp.Consumer
{
    public class DiscountCreatedConsumer : IConsumer<DiscountCreatedEvent>
    {
        public async Task Consume(ConsumeContext<DiscountCreatedEvent> context)
        {
            var jsonMessage = JsonSerializer.Serialize(context.Message);
            await Console.Out.WriteLineAsync($"Message from producer: { jsonMessage }");
        }
    }
}