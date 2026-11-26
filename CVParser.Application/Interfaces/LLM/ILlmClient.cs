namespace CVParser.Application.Interfaces.LLM;

public interface ILlmClient
{
    Task<string> CompleteAsync(string prompt, CancellationToken cancellationToken = default);
}
