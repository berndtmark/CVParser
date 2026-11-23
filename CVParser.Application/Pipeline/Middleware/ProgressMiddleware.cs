using System.Collections.Concurrent;
using CVParser.Application.Interfaces.UnitOfWork;
using CVParser.Application.Pipeline.Interfaces;
using CVParser.Domain.Entities;

namespace CVParser.Application.Middleware;

/// <summary>
/// Persists stage progress via <see cref="IUnitOfWorkFactory"/> so parallel stages each get
/// their own <see cref="IUnitOfWork"/> / DbContext.
/// Register inside <see cref="ErrorLoggingMiddleware"/> (after it in the Use chain) so stage
/// exceptions are recorded as failures before being swallowed.
/// </summary>
public sealed class ProgressMiddleware(IUnitOfWorkFactory uowFactory) : IStageMiddleware
{
    private readonly SemaphoreSlim _runInitLock = new(1, 1);
    private readonly ConcurrentDictionary<Guid, byte> _createdRuns = new();

    public async Task InvokeAsync(IPipelineStage stage, IPipelineContext context, StageDelegate next, CancellationToken ct)
    {
        await EnsurePipelineRunAsync(context, ct);

        using var uow = uowFactory.Create();

        var stageRun = StageRun.Start(context.Options.RunId, stage.Name);
        await uow.StageRunRepository.Add(stageRun);
        await uow.SaveChangesAsync(ct);

        try
        {
            await next(context, ct);
        }
        catch (Exception ex)
        {
            // Don't pass the caller's token: we still want to record failure/cancellation.
            stageRun.Fail(ex.Message);
            await uow.SaveChangesAsync(CancellationToken.None);
            throw;
        }

        stageRun.Complete();
        await uow.SaveChangesAsync(ct);
    }

    private async Task EnsurePipelineRunAsync(IPipelineContext context, CancellationToken ct)
    {
        if (_createdRuns.ContainsKey(context.Options.RunId))
            return;

        await _runInitLock.WaitAsync(ct);
        try
        {
            if (_createdRuns.ContainsKey(context.Options.RunId))
                return;

            using var uow = uowFactory.Create();
            if (await uow.PipelineRunRepository.Get(context.Options.RunId, ct) is null)
            {
                await uow.PipelineRunRepository.Add(PipelineRun.Start(context.Options.FileName, context.Options.RunId));
                await uow.SaveChangesAsync(ct);
            }

            _createdRuns.TryAdd(context.Options.RunId, 0);
        }
        finally
        {
            _runInitLock.Release();
        }
    }
}
