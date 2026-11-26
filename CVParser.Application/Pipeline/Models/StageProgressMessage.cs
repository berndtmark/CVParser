using CVParser.Domain.Entities;

namespace CVParser.Application.Pipeline.Models;

public sealed record StageProgressMessage(
    Guid RunId,
    string FileName,
    string Stage,
    RunStatus Status,
    DateTime Timestamp,
    string? Error = null);
