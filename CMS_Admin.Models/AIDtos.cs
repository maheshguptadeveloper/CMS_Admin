using System.Text.Json.Serialization;

namespace CMS_Admin.Models
{
    public class AISettings
    {
        public bool IsEnableAI { get; set; } = false;
        public string Provider { get; set; } = "Ollama";
        public string BaseUrl { get; set; } = "http://localhost:11434";
        public string Model { get; set; } = "qwen2.5:0.5b";
        public int TimeoutSeconds { get; set; } = 180;
        public int MaxTokens { get; set; } = 1500;
        public bool SendHistory { get; set; } = false;
        public bool IsEnableChat { get; set; } = true;
        public bool IsEnableContentGeneration { get; set; } = true;
    }

    public class AIChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public List<AIChatMessage>? History { get; set; }
    }

    public class AIChatMessage
    {
        public string Role { get; set; } = "user"; // "user", "assistant", "system"
        public string Content { get; set; } = string.Empty;
    }

    public class AIChatResponse
    {
        public bool Success { get; set; } = true;
        public string Answer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class AIStatusDto
    {
        public bool IsEnableAI { get; set; }
        public bool IsEnableChat { get; set; } = true;
        public bool IsEnableContentGeneration { get; set; } = true;
        public string Provider { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public class NewsToolResultDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public bool IsPublished { get; set; }
    }

    public class ChatIntentAnalysisResult
    {
        [JsonPropertyName("requiresRag")]
        public bool RequiresRag { get; set; }

        [JsonPropertyName("requiresNews")]
        public bool RequiresNews { get; set; }

        [JsonPropertyName("requiresEvents")]
        public bool RequiresEvents { get; set; }

        [JsonPropertyName("requiresRssNews")]
        public bool RequiresRssNews { get; set; }

        [JsonPropertyName("newsCount")]
        public int NewsCount { get; set; } = 5;

        [JsonPropertyName("eventsCount")]
        public int EventsCount { get; set; } = 5;

        [JsonPropertyName("rssCount")]
        public int RssCount { get; set; } = 5;

        [JsonPropertyName("rssQuery")]
        public string RssQuery { get; set; } = string.Empty;

        [JsonPropertyName("ragQuery")]
        public string RagQuery { get; set; } = string.Empty;
    }

    public class EventToolResultDto
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Date { get; set; } = string.Empty;
        public string? Time { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class OllamaApiChatRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = "qwen2.5:0.5b";

        [JsonPropertyName("messages")]
        public List<OllamaApiChatMessage> Messages { get; set; } = new();

        [JsonPropertyName("tools")]
        public List<OllamaToolDefinition>? Tools { get; set; }

        [JsonPropertyName("stream")]
        public bool Stream { get; set; } = false;

        [JsonPropertyName("format")]
        public string? Format { get; set; }

        [JsonPropertyName("options")]
        public Dictionary<string, object>? Options { get; set; }
    }

    public class OllamaToolDefinition
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "function";

        [JsonPropertyName("function")]
        public OllamaFunctionDefinition Function { get; set; } = new();
    }

    public class OllamaFunctionDefinition
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("parameters")]
        public OllamaFunctionParameters Parameters { get; set; } = new();
    }

    public class OllamaFunctionParameters
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "object";

        [JsonPropertyName("properties")]
        public Dictionary<string, OllamaParameterProperty> Properties { get; set; } = new();

        [JsonPropertyName("required")]
        public List<string> Required { get; set; } = new();
    }

    public class OllamaParameterProperty
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "integer";

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;
    }

    public class OllamaToolCall
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("function")]
        public OllamaFunctionCall? Function { get; set; }
    }

    public class OllamaFunctionCall
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("arguments")]
        public System.Text.Json.JsonElement Arguments { get; set; }
    }

    public class OllamaApiChatMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = "user";

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("tool_calls")]
        public List<OllamaToolCall>? ToolCalls { get; set; }
    }

    public class OllamaApiChatResponse
    {
        [JsonPropertyName("model")]
        public string? Model { get; set; }

        [JsonPropertyName("message")]
        public OllamaApiChatMessage? Message { get; set; }

        [JsonPropertyName("done")]
        public bool Done { get; set; }

        [JsonPropertyName("total_duration")]
        public long? TotalDuration { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }
}
