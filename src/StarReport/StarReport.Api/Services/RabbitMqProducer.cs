using RabbitMQ.Client;
using StarReport.Api.Interfaces;
using System.Text;
using System.Text.Json;

namespace StarReport.Api.Services
{
    public class RabbitMqProducer : IMessageProducer
    {
        private readonly string _queueName = "reports_queue";
        private readonly IConfiguration _configuration;
        private readonly string _hostname;

        public RabbitMqProducer(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

            var host = _configuration["RabbitMq:Host"];
            _hostname = string.IsNullOrEmpty(host) ? "localhost" : host;

            Console.WriteLine($"[RabbitMQ Config] Host definido como: {_hostname}");
        }

        public async void SendMessage<T>(T message)
        {
            // === R1.: Create a Rabbit Connection
            var factory = new ConnectionFactory { 
                HostName = _hostname,
                UserName = "guest",
                Password = "guest"
            };

            // === R2.: Async connections 
            await using var connection = await factory.CreateConnectionAsync();
            await using var channel = await connection.CreateChannelAsync();

            // === R3.: Qeue Declare
            await channel.QueueDeclareAsync(queue: _queueName,
                             durable: true,
                             exclusive: false,
                             autoDelete: false,
                             arguments: null);

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            // === R4.: Publish async message
            await channel.BasicPublishAsync(exchange: "",
                             routingKey: _queueName,
                             mandatory: false,
                             basicProperties: new RabbitMQ.Client.BasicProperties(),
                             body: body);

            Console.WriteLine($"***** StarReport *****");
            Console.WriteLine($"[RabbitMQ] Send message to '{_queueName}': {json}");
            Console.WriteLine($"***** StarReport *****");



            throw new NotImplementedException();
        }
    }
}
