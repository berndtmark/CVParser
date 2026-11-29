using System.Text.Json;
using System.Text.Json.Serialization;
using RabbitMQ.Client;

namespace CVParser.Infrastructure.Messaging;

/// <summary>
/// Shares one AMQP connection across publishers and consumers, and declares the exchange/queue
/// topology once on first connect.
/// </summary>
internal sealed class RabbitMqConnection(string connectionString) : IAsyncDisposable
{
    public const string ExchangeName = "cvparser.events";
    public const string ProgressQueueName = "cvparser.stage-progress";

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ConnectionFactory _factory = new() { Uri = new Uri(connectionString) };
    private readonly SemaphoreSlim _connectLock = new(1, 1);
    private IConnection? _connection;

    public async Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default)
    {
        var connection = await GetConnectionAsync(cancellationToken);
        return await connection.CreateChannelAsync(cancellationToken: cancellationToken);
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
