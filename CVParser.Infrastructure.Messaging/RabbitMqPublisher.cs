using System.Text.Json;
using CVParser.Application.Interfaces.Messaging;
using RabbitMQ.Client;

namespace CVParser.Infrastructure.Messaging;

internal sealed class RabbitMqPublisher(RabbitMqConnection connection) : IMessagePublisher
{
    public async Task PublishAsync<T>(T message, string? routingKey = null, CancellationToken cancellationToken = default) where T : class
    {
        await using var channel = await connection.CreateChannelAsync(cancellationToken);

        var body = JsonSerializer.SerializeToUtf8Bytes(message, RabbitMqConnection.JsonOptions);
        var props = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
        };

        await channel.BasicPublishAsync(
            exchange: RabbitMqConnection.ExchangeName,
            routingKey: routingKey ?? typeof(T).Name,
            mandatory: false,
            basicProperties: props,
            body: body,
            cancellationToken: cancellationToken);
    }
}
