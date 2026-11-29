using CVParser.Application.Pipeline.Models;
using Microsoft.Extensions.Logging;

namespace CVParser.Infrastructure.Messaging.Consumers;

internal sealed class StageProgressConsumer(RabbitMqConnection connection, ILogger<StageProgressConsumer> logger)
    : RabbitMqConsumerBase<StageProgressMessage>(connection, logger)
{
    protected override string QueueName => "cvparser.stage-progress";
    protected override string RoutingKey => "stage.#";

    protected override Task HandleAsync(StageProgressMessage message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "StageProgress [{RunId}] {FileName} | {Stage} -> {Status}{Error}",
            message.RunId,
            message.FileName,
            message.Stage,
            message.Status,
            message.Error is null ? "" : $" ({message.Error})");

        return Task.CompletedTask;
    }
}
