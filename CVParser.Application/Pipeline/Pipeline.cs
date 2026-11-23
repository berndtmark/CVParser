using CVParser.Application.Pipeline.Interfaces;

namespace CVParser.Application.Pipeline;

public sealed class Pipeline<TContext> where TContext : IPipelineContext, new()
{
    private readonly IReadOnlyList<IReadOnlyList<(IPipelineStage Stage, StageDelegate Invoke)>> _groups;

    internal Pipeline(IReadOnlyList<IReadOnlyList<(IPipelineStage, StageDelegate)>> groups) => _groups = groups;

    /// <summary>Names of all stages, in order (e.g. to populate a UI picker).</summary>
    public IEnumerable<string> Stages => _groups.SelectMany(g => g).Select(s => s.Stage.Name);

    /// <summary>Creates a context from <paramref name="options"/>, runs every enabled stage group, and returns it.</summary>
    public async Task<TContext> RunAsync(IPipelineOptions options, CancellationToken ct = default)
    {
        var context = new TContext { Options = options };
        foreach (var group in _groups)
        {
            ct.ThrowIfCancellationRequested();

            var enabled = group.Where(s => options.IsEnabled(s.Stage.Name)).ToArray();
            if (enabled.Length == 0)
                continue;

            if (enabled.Length == 1)
                await enabled[0].Invoke(context, ct);
            else
                await Task.WhenAll(enabled.Select(s => s.Invoke(context, ct)));
        }

        return context;
    }
}
