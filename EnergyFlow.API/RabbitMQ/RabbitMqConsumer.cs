using EnergyFlow.API.Hubs;
using Microsoft.AspNetCore.SignalR;
using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace EnergyFlow.API.RabbitMQ
{
    public class RabbitMqConsumer : BackgroundService
    {
        private readonly IHubContext<StreamingHub> _hubContext;
        public RabbitMqConsumer(IHubContext<StreamingHub> hubContext)
        {
            _hubContext = hubContext;
        }
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost"
            };
            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: "energy_market_queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    Console.WriteLine($"Message received: {message}");

                    await _hubContext.Clients.All.SendAsync(
                    "ReceiveEnergyData",
                    message);
                };
            channel.BasicConsume(
                queue: "energy_market_queue",
                autoAck: true,
                consumer: consumer);

            return Task.CompletedTask;
        }
    }
}
