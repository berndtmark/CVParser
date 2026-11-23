namespace CVParser.Application.Pipeline.Interfaces;

/// <summary>Per-run configuration handed to the pipeline.</summary>
public interface IPipelineOptions
{
    /// <summary>Id of the <c>PipelineRun</c> created before starting the pipeline.</summary>
    Guid RunId { get; }

    /// <summary>The file this run is processing.</summary>
    string FileName { get; }

    bool IsEnabled(string stage);
}
