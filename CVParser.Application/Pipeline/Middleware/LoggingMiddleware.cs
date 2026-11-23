using System.Diagnostics;
using CVParser.Application.Pipeline.Interfaces;
using Microsoft.Extensions.Logging;

namespace CVParser.Application.Middleware;

/// <summary>
/// Logs stage start, completion timing, and any stage exception (swallowing non-cancellation
/// exceptions so the pipeline carries on with the next stage).
/// </summary>
public sealed class LoggingMiddleware(ILogger<LoggingMiddleware> log) : IStageMiddleware
{
    public async Task InvokeAsync(IPipelineStage stage, IPipelineContext context, StageDelegate next, CancellationToken ct)
    {
        var sw = Stopwatch.StartNew();
        log.LogInformation("{Stage} starting", stage.Name);
        try
        {
            await next(context, ct);
            log.LogInformation("{Stage} done in {Ms}ms", stage.Name, sw.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw; // shutdown, not a stage failure
        }
        catch (Exception ex)
        {
            log.LogError(ex, "{Stage} failed after {Ms}ms", stage.Name, sw.ElapsedMilliseconds);
        }
    }
}
