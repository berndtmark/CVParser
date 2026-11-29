using System.Text.Json;
using CVParser.Application.Pipeline.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CVParser.Infrastructure.Messaging.Consumers;

internal sealed class StageProgressConsumer(RabbitMqConnection connection, ILogger<StageProgressConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, ea) =>
        {
            var message = JsonSerializer.Deserialize<StageProgressMessage>(ea.Body.Span, RabbitMqConnection.JsonOptions);
            if (message is not null)
            {
                logger.LogInformation(
                    "StageProgress [{RunId}] {FileName} | {Stage} -> {Status}{Error}",
                    message.RunId,
                    message.FileName,
                    message.Stage,
                    message.Status,
                    message.Error is null ? "" : $" ({message.Error})");
            }

            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false, stoppingToken);
        };

        await channel.BasicConsumeAsync(
            queue: RabbitMqConnection.ProgressQueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal host shutdown
        }
    }
}
