namespace Mora.Application.Common.Interfaces;

/// <summary>
/// Optional free LLM text generation abstraction (supports Gemini free tier, local Ollama,
/// and returns null when no external LLM is configured so built-in NLP fallbacks run).
/// </summary>
public interface IAiTextService
{
    Task<string?> GenerateAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
}
