// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Text.Json.Serialization;

namespace FStu.Models;

public enum AIServiceType
{
    Ollama,
    OpenAI,
    Claude
}

public class AppSettings
{
    [JsonPropertyName("aiServiceType")]
    public AIServiceType AIServiceType { get; set; } = AIServiceType.Ollama;

    [JsonPropertyName("ollamaBaseUrl")]
    public string OllamaBaseUrl { get; set; } = "http://localhost:11434";

    [JsonPropertyName("ollamaModel")]
    public string OllamaModel { get; set; } = "llama3.2";

    [JsonPropertyName("openAiApiKey")]
    public string OpenAiApiKey { get; set; } = string.Empty;

    [JsonPropertyName("openAiBaseUrl")]
    public string OpenAiBaseUrl { get; set; } = "https://api.openai.com/v1";

    [JsonPropertyName("openAiModel")]
    public string OpenAiModel { get; set; } = "gpt-4";

    [JsonPropertyName("claudeApiKey")]
    public string ClaudeApiKey { get; set; } = string.Empty;

    [JsonPropertyName("claudeBaseUrl")]
    public string ClaudeBaseUrl { get; set; } = "https://api.minimaxi.com/anthropic";

    [JsonPropertyName("claudeModel")]
    public string ClaudeModel { get; set; } = "claude-3-5-sonnet-20241022";
}
