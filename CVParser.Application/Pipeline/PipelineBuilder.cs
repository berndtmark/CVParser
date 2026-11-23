using CVParser.Application.Pipeline.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CVParser.Application.Pipeline;

public sealed class PipelineBuilder<TContext>(IServiceProvider services) : IPipelineBuilder<TContext>
    where TContext : IPipelineContext, new()
{
    private readonly List<IReadOnlyList<IPipelineStage<TContext>>> _groups = [];
    private readonly List<IStageMiddleware> _middleware = [];

    public IPipelineBuilder<TContext> Add<TStage>() where TStage : class, IPipelineStage<TContext> =>
        Add(ActivatorUtilities.GetServiceOrCreateInstance<TStage>(services));

    public IPipelineBuilder<TContext> Add(IPipelineStage<TContext> stage)
    {
        _groups.Add([stage]);
        return this;
    }

    public IPipelineBuilder<TContext> AddParallel(Action<IParallelStageBuilder<TContext>> configure)
    {
        var group = new ParallelStageBuilder(services);
        configure(group);
        if (group.Stages.Count == 0)
            throw new InvalidOperationException("Parallel group needs at least one stage.");

        _groups.Add(group.Stages);
        return this;
    }

    public IPipelineBuilder<TContext> Use<TMiddleware>() where TMiddleware : class, IStageMiddleware
    {
        _middleware.Add(ActivatorUtilities.GetServiceOrCreateInstance<TMiddleware>(services));
        return this;
    }

    public Pipeline<TContext> Build()
    {
        if (_groups.Count == 0)
            throw new InvalidOperationException("Pipeline needs at least one stage.");

        var composed = _groups
            .Select(group => (IReadOnlyList<(IPipelineStage, StageDelegate)>)group.Select(WrapStage).ToArray())
            .ToArray();

        return new Pipeline<TContext>(composed);
    }

    private (IPipelineStage, StageDelegate) WrapStage(IPipelineStage<TContext> stage)
    {
        StageDelegate next = (ctx, ct) => stage.ExecuteAsync((TContext)ctx, ct);
        foreach (var mw in Enumerable.Reverse(_middleware))
        {
            var inner = next;
            var current = mw;
            next = (ctx, ct) => current.InvokeAsync(stage, ctx, inner, ct);
        }
        return (stage, next);
    }

    private sealed class ParallelStageBuilder(IServiceProvider services) : IParallelStageBuilder<TContext>
    {
        public List<IPipelineStage<TContext>> Stages { get; } = [];

        public IParallelStageBuilder<TContext> Add<TStage>() where TStage : class, IPipelineStage<TContext> =>
            Add(ActivatorUtilities.GetServiceOrCreateInstance<TStage>(services));

        public IParallelStageBuilder<TContext> Add(IPipelineStage<TContext> stage)
        {
            Stages.Add(stage);
            return this;
        }
    }
}
