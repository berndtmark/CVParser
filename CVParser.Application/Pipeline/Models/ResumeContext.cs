using System.Collections.Concurrent;
using CVParser.Application.Pipeline.Interfaces;

namespace CVParser.Application.Pipeline.Models;

/// <summary>Shared state passed through every pipeline stage.</summary>
public sealed class ResumeContext : IPipelineContext
{
    public IPipelineOptions Options { get; init; } = null!; // always set by Pipeline<T>.RunAsync

    public string? RawText { get; set; }
    public Dictionary<string, string> Sections { get; } = new(StringComparer.OrdinalIgnoreCase);
    public ContactInfo? Contact { get; set; }
    public IReadOnlyList<string>? Skills { get; set; }

    public ConcurrentBag<string> Warnings { get; } = [];
}
