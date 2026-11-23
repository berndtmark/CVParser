namespace CVParser.Application.Pipeline.Interfaces;

public interface IParallelStageBuilder<TContext> where TContext : IPipelineContext, new()
{
    IParallelStageBuilder<TContext> Add<TStage>() where TStage : class, IPipelineStage<TContext>;
    IParallelStageBuilder<TContext> Add(IPipelineStage<TContext> stage);
}

public interface IPipelineBuilder<TContext> where TContext : IPipelineContext, new()
{
    IPipelineBuilder<TContext> Add<TStage>() where TStage : class, IPipelineStage<TContext>;
    IPipelineBuilder<TContext> Add(IPipelineStage<TContext> stage);
    IPipelineBuilder<TContext> AddParallel(Action<IParallelStageBuilder<TContext>> configure);
    IPipelineBuilder<TContext> Use<TMiddleware>() where TMiddleware : class, IStageMiddleware;
    Pipeline<TContext> Build();
}
