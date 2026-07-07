using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace IT_Messaging.Services;

public class RabbitMqPublisherService(IConfiguration config, ILogger<RabbitMqPublisherService> logger)
{
    public async Task PublishAsync(string queue, object message)
    {
        var factory = BuildFactory();
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        await channel.BasicPublishAsync(exchange: "", routingKey: queue, body: body);

        logger.LogInformation("Published 1 message to queue '{Queue}'", queue);
    }

    private ConnectionFactory BuildFactory()
    {
        var s = config.GetSection("RabbitMQ");
        return new ConnectionFactory
        {
            HostName = s["Host"] ?? "localhost",
            Port    = int.TryParse(s["Port"], out var p) ? p : 5672,
            UserName = s["Username"] ?? "guest",
            Password = s["Password"] ?? "guest",
            VirtualHost = s["VirtualHost"] ?? "/"
        };
    }
}
