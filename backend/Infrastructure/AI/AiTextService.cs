using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Mora.Application.Common.Interfaces;
using Mora.Infrastructure.Options;

namespace Mora.Infrastructure.AI;

public sealed class AiTextService(
    IOptions<AiOptions> options,
    ILogger<AiTextService> logger) : IAiTextService
{
    private static readonly HttpClient SharedHttp = new() { Timeout = TimeSpan.FromSeconds(8) };
    private readonly AiOptions _options = options.Value;

    public async Task<string?> GenerateAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var provider = _options.Provider?.Trim() ?? "Auto";
        if (string.Equals(provider, "Builtin", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        if ((string.Equals(provider, "Gemini", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(provider, "Auto", StringComparison.OrdinalIgnoreCase)) &&
            !string.IsNullOrWhiteSpace(_options.GeminiApiKey))
        {
            var gemini = await TryGeminiAsync(systemPrompt, userPrompt, cancellationToken);
            if (!string.IsNullOrWhiteSpace(gemini))
                return gemini;
        }

        if (string.Equals(provider, "Ollama", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(provider, "Auto", StringComparison.OrdinalIgnoreCase))
        {
            var ollama = await TryOllamaAsync(systemPrompt, userPrompt, cancellationToken);
            if (!string.IsNullOrWhiteSpace(ollama))
                return ollama;
        }

        return null;
    }

    private async Task<string?> TryGeminiAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken)
    {
        try
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_options.GeminiModel}:generateContent?key={_options.GeminiApiKey}";
            var payload = new
            {
                system_instruction = new { parts = new[] { new { text = systemPrompt } } },
                contents = new[] { new { parts = new[] { new { text = userPrompt } } } },
                generationConfig = new { temperature = 0.4, maxOutputTokens = 500 }
            };

            using var resp = await SharedHttp.PostAsJsonAsync(url, payload, cancellationToken);
            if (!resp.IsSuccessStatusCode) return null;

            using var doc = await JsonDocument.ParseAsync(
                await resp.Content.ReadAsStreamAsync(cancellationToken),
                cancellationToken: cancellationToken);

            if (doc.RootElement.TryGetProperty("candidates", out var candidates) &&
                candidates.GetArrayLength() > 0 &&
                candidates[0].TryGetProperty("content", out var content) &&
                content.TryGetProperty("parts", out var parts) &&
                parts.GetArrayLength() > 0 &&
                parts[0].TryGetProperty("text", out var text))
            {
                return text.GetString()?.Trim();
            }
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "Gemini free-tier call failed; falling back to built-in AI.");
        }

        return null;
    }

    private async Task<string?> TryOllamaAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken)
    {
        try
        {
            var baseUrl = _options.OllamaUrl.TrimEnd('/');
            var payload = new
            {
                model = _options.OllamaModel,
                stream = false,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                }
            };

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(4));
            using var resp = await SharedHttp.PostAsJsonAsync($"{baseUrl}/api/chat", payload, cts.Token);
            if (!resp.IsSuccessStatusCode) return null;

            using var doc = await JsonDocument.ParseAsync(
                await resp.Content.ReadAsStreamAsync(cancellationToken),
                cancellationToken: cancellationToken);

            if (doc.RootElement.TryGetProperty("message", out var msg) &&
                msg.TryGetProperty("content", out var content))
            {
                return content.GetString()?.Trim();
            }
        }
        catch
        {
            // Ollama not running locally; fall back silently to built-in AI
        }

        return null;
    }
}
