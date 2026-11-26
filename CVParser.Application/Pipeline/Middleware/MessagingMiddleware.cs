using CVParser.Application.Interfaces.Messaging;
using CVParser.Application.Pipeline.Interfaces;
using CVParser.Application.Pipeline.Models;
using CVParser.Domain.Entities;

namespace CVParser.Application.Middleware;

/// <summary>
/// Publishes stage lifecycle events (Running / Succeeded / Failed) via <see cref="IMessagePublisher"/>.
/// Register inside <see cref="LoggingMiddleware"/> so stage exceptions are published before being swallowed.
/// </summary>
public sealed class MessagingMiddleware(IMessagePublisher publisher) : IStageMiddleware
{
    public async Task InvokeAsync(IPipelineStage stage, IPipelineContext context, StageDelegate next, CancellationToken ct)
    {
        await publisher.PublishAsync(
            new StageProgressMessage(context.Options.RunId, context.Options.FileName, stage.Name, RunStatus.Running, DateTime.UtcNow),
            "stage.running",
            ct);

        try
        {
            await next(context, ct);
        }
        catch (Exception ex)
        {
            await publisher.PublishAsync(
                new StageProgressMessage(context.Options.RunId, context.Options.FileName, stage.Name, RunStatus.Failed, DateTime.UtcNow, ex.Message),
                "stage.failed",
                CancellationToken.None);
            throw;
        }

        await publisher.PublishAsync(
            new StageProgressMessage(context.Options.RunId, context.Options.FileName, stage.Name, RunStatus.Succeeded, DateTime.UtcNow),
            "stage.succeeded",
            ct);
    }
}
