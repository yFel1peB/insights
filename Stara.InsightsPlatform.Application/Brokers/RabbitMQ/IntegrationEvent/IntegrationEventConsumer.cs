using MassTransit;
using Sequor.Events;

namespace Stara.InsightsPlatform.Application.Brokers.RabbitMQ.IntegrationEvent
{
    public class IntegrationEventConsumer : IConsumer<DataIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<DataIntegrationEvent> message)
        {
            Console.WriteLine($"Mensagem Recebida: {message.Message}");
            await Task.CompletedTask;
        }
    }
}