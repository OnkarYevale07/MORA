namespace Mora.Infrastructure.Options;

public sealed class AiOptions
{
    public const string SectionName = "Ai";

    /// <summary>
    /// Auto (Gemini if key set, else Ollama if reachable, else Builtin),
    /// Gemini, Ollama, or Builtin.
    /// </summary>
    public string Provider { get; init; } = "Auto";
    public string OllamaUrl { get; init; } = "http://localhost:11434";
    public string OllamaModel { get; init; } = "llama3.2";
    public string GeminiApiKey { get; init; } = string.Empty;
    public string GeminiModel { get; init; } = "gemini-2.5-flash";
}
