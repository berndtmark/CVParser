using CVParser.Application.Pipeline.Interfaces;
using CVParser.Application.Pipeline.Models;

namespace CVParser.Application.Stages;

/// <summary>Parses the Skills section into individual skill names. Independent of ContactExtraction, so it can run in parallel.</summary>
public sealed class SkillsExtractionStage : IPipelineStage<ResumeContext>
{
    public string Name => "SkillsExtraction";

    public Task ExecuteAsync(ResumeContext context, CancellationToken ct = default)
    {
        if (!context.Sections.TryGetValue("Skills", out var section) || string.IsNullOrWhiteSpace(section))
        {
            context.Warnings.Add($"{Name}: no Skills section found.");
            context.Skills = [];
            return Task.CompletedTask;
        }

        context.Skills = section
            .Split([',', '|', '\n', '\r', '•', '-'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return Task.CompletedTask;
    }
}
