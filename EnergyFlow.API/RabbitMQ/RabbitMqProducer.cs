using System.Text;
using RabbitMQ.Client;

namespace EnergyFlow.API.RabbitMQ
{
    public class RabbitMqProducer
    {
            public void SendMessage(string message)
            {
                var factory = new ConnectionFactory()
                {
                    HostName = "localhost"
                };
                
                using var connection = factory.CreateConnection();
                using var channel = connection.CreateModel();

                channel.QueueDeclare(
                    queue: "energy_market_queue",
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                var body = Encoding.UTF8.GetBytes(message);

                channel.BasicPublish(
                    exchange: "",
                    routingKey: "energy_market_queue",
                    basicProperties: null,
                    body: body);

                Console.WriteLine($"Message sent: {message}");
            }
        }
    }
