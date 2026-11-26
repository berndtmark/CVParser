using System.Text.Json;
using System.Text.Json.Serialization;
using CVParser.Application.Interfaces.Messaging;
using RabbitMQ.Client;

namespace CVParser.Infrastructure.Messaging;

/// <summary>
/// Thread-safe RabbitMQ publisher: shares one AMQP connection and opens a lightweight channel
/// per publish so parallel pipeline stages can publish concurrently.
/// </summary>
public sealed class RabbitMqPublisher(string connectionString) : IMessagePublisher, IAsyncDisposable
{
    public const string ExchangeName = "cvparser.events";
    public const string ProgressQueueName = "cvparser.stage-progress";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ConnectionFactory _factory = new() { Uri = new Uri(connectionString) };
    private readonly SemaphoreSlim _connectLock = new(1, 1);
    private IConnection? _connection;

    public async Task PublishAsync<T>(T message, string? routingKey = null, CancellationToken cancellationToken = default) where T : class
    {
        var connection = await GetConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        var body = JsonSerializer.SerializeToUtf8Bytes(message, JsonOptions);
        var props = new BasicProperties
        {
            ContentType = "application/json",
            DeliveryMode = DeliveryModes.Persistent,
        };

        await channel.BasicPublishAsync(
            exchange: ExchangeName,
            routingKey: routingKey ?? typeof(T).Name,
            mandatory: false,
            basicProperties: props,
            body: body,
            cancellationToken: cancellationToken);
    }

    private async Task<IConnection> GetConnectionAsync(CancellationToken cancellationToken)
    {
        if (_connection is { IsOpen: true })
            return _connection;

        await _connectLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection is { IsOpen: true })
                return _connection;

            _connection = await _factory.CreateConnectionAsync(cancellationToken);

            // Ensure exchange + progress queue exist so messages are routable immediately.
            await using var channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);
            await channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Topic, durable: true, cancellationToken: cancellationToken);
            await channel.QueueDeclareAsync(ProgressQueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
            await channel.QueueBindAsync(ProgressQueueName, ExchangeName, "stage.#", cancellationToken: cancellationToken);

            return _connection;
        }
        finally
        {
            _connectLock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
        _connectLock.Dispose();
    }
}
