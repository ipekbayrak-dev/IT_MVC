using System.Text;
using IT_Messaging.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace IT_Messaging.Services;

public class RabbitMqConsumerService(
    IConfiguration config,
    MessageStore store,
    ILogger<RabbitMqConsumerService> logger) : BackgroundService
{
    private const string Queue = "northwind-products";
    private IConnection? _connection;
    private IChannel? _channel;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var factory = BuildFactory();
            _connection = await factory.CreateConnectionAsync(stoppingToken);
            _channel    = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);

            await _channel.QueueDeclareAsync(Queue, durable: true, exclusive: false,
                autoDelete: false, cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);
            consumer.ReceivedAsync += async (_, ea) =>
            {
                var body = Encoding.UTF8.GetString(ea.Body.ToArray());
                store.Add(new ReceivedMessage { Queue = Queue, Body = body, ReceivedAt = DateTime.UtcNow });
                logger.LogInformation("Consumed message from '{Queue}'", Queue);
                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            };

            await _channel.BasicConsumeAsync(Queue, autoAck: false, consumer: consumer,
                cancellationToken: stoppingToken);

            logger.LogInformation("RabbitMQ consumer listening on '{Queue}'", Queue);

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown — ignore
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "RabbitMQ consumer encountered a fatal error");
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_channel is not null)
            await _channel.CloseAsync(cancellationToken);
        if (_connection is not null)
            await _connection.CloseAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }

    private ConnectionFactory BuildFactory()
    {
        var s = config.GetSection("RabbitMQ");
        return new ConnectionFactory
        {
            HostName    = s["Host"] ?? "localhost",
            Port        = int.TryParse(s["Port"], out var p) ? p : 5672,
            UserName    = s["Username"] ?? "guest",
            Password    = s["Password"] ?? "guest",
            VirtualHost = s["VirtualHost"] ?? "/"
        };
    }
}
