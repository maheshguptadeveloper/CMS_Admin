using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.Models;
using CMS_Admin.Models.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CMS_Admin.BAL.Services
{
    public class AIService : IAIService
    {
        private readonly HttpClient _httpClient;
        private readonly AISettings _settings;
        private readonly IFileLoggerService _logger;
        private readonly INewsService _newsService;
        private readonly IEventService _eventService;
        private readonly IKnowledgeBaseService _knowledgeBaseService;
        private readonly IServiceProvider _serviceProvider;

        private const string SystemPrompt = 
            "You are Maahi, the official AI assistant for Anand Nagar City. " +
            "STRICT POLICY: You are FULLY RESTRICTED to answering ONLY based on the official Anand Nagar City knowledge base documents, public services, published news, upcoming events, and municipal information. " +
            "You MUST NEVER answer questions about external general world trivia, general geography, politics, sports, entertainment, or other states or countries (such as 'capital of assam', world history, general facts outside Anand Nagar). " +
            "If the user asks ANY question outside the Anand Nagar City documents and knowledge base, you MUST decline and reply: " +
            "\"I apologize, but I am strictly restricted to providing information from the official Anand Nagar City knowledge base and documents. I do not have information about that in our city documents. Please feel free to ask about Anand Nagar City administration, public services, places, news, events, or municipal documents.\" " +
            "When the user asks about latest news, news articles, or CMS news updates, you MUST call the get_latest_news tool to retrieve actual records from the CMS database. " +
            "When the user asks about upcoming events, programs, or festivals, you MUST call the get_upcoming_events tool to retrieve actual records from the CMS database. " +
            "Never invent, assume, or hallucinate records.";

        private static readonly List<OllamaToolDefinition> AvailableTools = new()
        {
            new OllamaToolDefinition
            {
                Type = "function",
                Function = new OllamaFunctionDefinition
                {
                    Name = "get_latest_news",
                    Description = "Retrieves the latest published news articles from the Anand Nagar City CMS database. Always call this function when the user asks about latest news, news articles, or CMS news updates.",
                    Parameters = new OllamaFunctionParameters
                    {
                        Type = "object",
                        Properties = new Dictionary<string, OllamaParameterProperty>
                        {
                            {
                                "count",
                                new OllamaParameterProperty
                                {
                                    Type = "integer",
                                    Description = "Number of latest news articles to retrieve (integer between 1 and 10, default 5)."
                                }
                            }
                        },
                        Required = new List<string>()
                    }
                }
            },
            new OllamaToolDefinition
            {
                Type = "function",
                Function = new OllamaFunctionDefinition
                {
                    Name = "get_upcoming_events",
                    Description = "Retrieves upcoming events, programs, festivals, and activities scheduled in Anand Nagar City from the CMS database.",
                    Parameters = new OllamaFunctionParameters
                    {
                        Type = "object",
                        Properties = new Dictionary<string, OllamaParameterProperty>
                        {
                            {
                                "count",
                                new OllamaParameterProperty
                                {
                                    Type = "integer",
                                    Description = "Number of upcoming events to retrieve (integer between 1 and 10, default 5)."
                                }
                            }
                        },
                        Required = new List<string>()
                    }
                }
            },
            new OllamaToolDefinition
            {
                Type = "function",
                Function = new OllamaFunctionDefinition
                {
                    Name = "get_rss_news",
                    Description = "Retrieves latest external syndicated RSS news feed articles fetched from registered feeds. Always call this function when the user asks about RSS feeds, external news feeds, syndicated headlines, or imported news.",
                    Parameters = new OllamaFunctionParameters
                    {
                        Type = "object",
                        Properties = new Dictionary<string, OllamaParameterProperty>
                        {
                            {
                                "count",
                                new OllamaParameterProperty
                                {
                                    Type = "integer",
                                    Description = "Number of RSS articles to retrieve (integer between 1 and 10, default 5)."
                                }
                            },
                            {
                                "query",
                                new OllamaParameterProperty
                                {
                                    Type = "string",
                                    Description = "Optional search query or topic to filter RSS articles."
                                }
                            }
                        },
                        Required = new List<string>()
                    }
                }
            }
        };

        public AIService(
            HttpClient httpClient, 
            IOptions<AISettings> aiOptions, 
            IFileLoggerService logger, 
            INewsService newsService,
            IEventService eventService,
            IKnowledgeBaseService knowledgeBaseService,
            IServiceProvider serviceProvider)
        {
            _httpClient = httpClient;
            _settings = aiOptions.Value ?? new AISettings();
            _logger = logger;
            _newsService = newsService;
            _eventService = eventService;
            _knowledgeBaseService = knowledgeBaseService;
            _serviceProvider = serviceProvider;

            if (!string.IsNullOrWhiteSpace(_settings.BaseUrl))
            {
                var baseUrl = _settings.BaseUrl.TrimEnd('/') + "/";
                if (_httpClient.BaseAddress == null)
                {
                    _httpClient.BaseAddress = new Uri(baseUrl);
                }
            }

            var timeoutSeconds = _settings.TimeoutSeconds > 0 ? _settings.TimeoutSeconds : 180;
            _httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
        }

        public bool IsAIEnabled() => _settings.IsEnableAI;
        public bool IsChatEnabled() => _settings.IsEnableAI && _settings.IsEnableChat;
        public bool IsContentGenerationEnabled() => _settings.IsEnableAI && _settings.IsEnableContentGeneration;

        public string GetModelName() => _settings.Model ?? "qwen2.5:0.5b";

        public async Task<AIStatusDto> GetStatusAsync()
        {
            var status = new AIStatusDto
            {
                IsEnableAI = _settings.IsEnableAI,
                IsEnableChat = _settings.IsEnableAI && _settings.IsEnableChat,
                IsEnableContentGeneration = _settings.IsEnableAI && _settings.IsEnableContentGeneration,
                Provider = _settings.Provider,
                Model = _settings.Model,
                IsAvailable = false
            };

            if (!_settings.IsEnableAI)
            {
                return status;
            }

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                var response = await _httpClient.GetAsync("api/tags", cts.Token);
                status.IsAvailable = response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Ollama health ping failed: {ex.Message}", nameof(AIService));
                status.IsAvailable = false;
            }

            return status;
        }

        public async Task<AIChatResponse> ChatAsync(AIChatRequest request, long userId)
        {
            if (!_settings.IsEnableAI)
            {
                return new AIChatResponse
                {
                    Success = false,
                    Answer = "AI Chatbot is currently disabled. Please enable 'IsEnableAI' in appsettings configuration.",
                    Model = _settings.Model,
                    ErrorMessage = "AI is disabled by configuration."
                };
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return new AIChatResponse
                {
                    Success = false,
                    Answer = "Message cannot be empty.",
                    Model = _settings.Model,
                    ErrorMessage = "Empty message provided."
                };
            }

            try
            {
                var userPrompt = request.Message.Trim();
                var maxTokens = _settings.MaxTokens > 0 ? _settings.MaxTokens : 1500;

                _logger.LogInformation($"AI chat request received for User {userId}: '{userPrompt}'", nameof(AIService));

                // 1. Analyze capabilities required by user request (RAG, News Tool, Events Tool, RSS Tool, combinations, or general chat)
                var intent = await AnalyzeIntentAsync(userPrompt);

                _logger.LogInformation($"[AI Capabilities] User {userId} - RequiresRag: {intent.RequiresRag}, RequiresNews: {intent.RequiresNews}, RequiresEvents: {intent.RequiresEvents}, RequiresRssNews: {intent.RequiresRssNews}, NewsCount: {intent.NewsCount}, EventsCount: {intent.EventsCount}, RssCount: {intent.RssCount}, RagQuery: '{intent.RagQuery}', RssQuery: '{intent.RssQuery}'", nameof(AIService));

                int activeCapabilities = (intent.RequiresRag ? 1 : 0) + (intent.RequiresNews ? 1 : 0) + (intent.RequiresEvents ? 1 : 0) + (intent.RequiresRssNews ? 1 : 0);

                // ========================================================
                // CASE 1: ZERO CAPABILITIES (Greetings or Uncategorized Question)
                // ========================================================
                if (activeCapabilities == 0)
                {
                    // A. Pure greetings (e.g. "Hello", "Hi", "Namaste", "Good morning")
                    if (IsPureGreeting(userPrompt))
                    {
                        return new AIChatResponse
                        {
                            Success = true,
                            Answer = "Hello! I am Maahi, the official AI Assistant for Anand Nagar City. I can help answer questions from our official city knowledge base, uploaded documents, public services, latest news, and upcoming events. How can I assist you with Anand Nagar City today?",
                            Model = _settings.Model,
                            Timestamp = DateTime.UtcNow
                        };
                    }

                    // B. For ANY other query (e.g. "Capital of assam", general questions):
                    // First search the Knowledge Base documents in case it's in an uploaded city document!
                    _logger.LogInformation($"[AI Fallback RAG] Checking Knowledge Base for uncategorized prompt for User {userId}: '{userPrompt}'", nameof(AIService));
                    var ragAnswer = await ExecuteRagQueryAsync(userPrompt, maxTokens);
                    if (!string.IsNullOrWhiteSpace(ragAnswer) && 
                        !ragAnswer.StartsWith("I couldn't find this information in the official Anand Nagar City knowledge base", StringComparison.OrdinalIgnoreCase))
                    {
                        return new AIChatResponse
                        {
                            Success = true,
                            Answer = ragAnswer,
                            Model = _settings.Model,
                            Timestamp = DateTime.UtcNow
                        };
                    }

                    // C. The question is OUTSIDE the knowledge base!
                    // FULLY RESTRICT: Do NOT call general LLM memory. Politely decline as requested by administrator.
                    _logger.LogInformation($"[AI Out of KB] Prompt '{userPrompt}' is not in city knowledge base. Refusing out-of-scope question.", nameof(AIService));
                    return new AIChatResponse
                    {
                        Success = true,
                        Answer = "I apologize, but I am strictly restricted to providing information from the official Anand Nagar City knowledge base and documents. I do not have information about that in our city documents. Please feel free to ask about Anand Nagar City administration, public services, places, news, events, or municipal documents.",
                        Model = _settings.Model,
                        Timestamp = DateTime.UtcNow
                    };
                }

                // ========================================================
                // CASE 2: SINGLE CAPABILITY
                // ========================================================
                if (activeCapabilities == 1)
                {
                    if (intent.RequiresRag)
                    {
                        _logger.LogInformation($"[AI RAG Only] Executing RAG search for User {userId}: '{intent.RagQuery}'", nameof(AIService));
                        var ragAnswer = await ExecuteRagQueryAsync(intent.RagQuery, maxTokens);
                        if (ragAnswer.StartsWith("I couldn't find this information in the official Anand Nagar City knowledge base", StringComparison.OrdinalIgnoreCase))
                        {
                            ragAnswer = "I apologize, but I am strictly restricted to providing information from the official Anand Nagar City knowledge base and documents. I do not have information about that in our city documents. Please feel free to ask about Anand Nagar City administration, public services, places, news, events, or municipal documents.";
                        }
                        return new AIChatResponse
                        {
                            Success = true,
                            Answer = ragAnswer,
                            Model = _settings.Model,
                            Timestamp = DateTime.UtcNow
                        };
                    }

                    if (intent.RequiresNews)
                    {
                        _logger.LogInformation($"[AI News Tool Only] Executing GetLatestNews({intent.NewsCount}) for User {userId}", nameof(AIService));
                        var newsList = _newsService.GetLatestNewsForTool(intent.NewsCount);
                        if (newsList == null || newsList.Count == 0)
                        {
                            return new AIChatResponse
                            {
                                Success = true,
                                Answer = "No published news was found.",
                                Model = _settings.Model,
                                Timestamp = DateTime.UtcNow
                            };
                        }

                        return new AIChatResponse
                        {
                            Success = true,
                            Answer = FormatNewsFallbackAnswer(newsList),
                            Model = _settings.Model,
                            Timestamp = DateTime.UtcNow
                        };
                    }

                    if (intent.RequiresEvents)
                    {
                        _logger.LogInformation($"[AI Events Tool Only] Executing GetUpcomingEvents({intent.EventsCount}) for User {userId}", nameof(AIService));
                        var eventsList = GetUpcomingEventsFromService(intent.EventsCount);
                        if (eventsList == null || eventsList.Count == 0)
                        {
                            return new AIChatResponse
                            {
                                Success = true,
                                Answer = "No upcoming events were found in Anand Nagar City.",
                                Model = _settings.Model,
                                Timestamp = DateTime.UtcNow
                            };
                        }

                        return new AIChatResponse
                        {
                            Success = true,
                            Answer = FormatEventsFallbackAnswer(eventsList),
                            Model = _settings.Model,
                            Timestamp = DateTime.UtcNow
                        };
                    }

                    if (intent.RequiresRssNews)
                    {
                        _logger.LogInformation($"[AI RSS Tool Only] Executing GetRssNews({intent.RssCount}, query='{intent.RssQuery}') for User {userId}", nameof(AIService));
                        var rssAnswer = ExecuteRssTool(intent.RssQuery, intent.RssCount);
                        return new AIChatResponse
                        {
                            Success = true,
                            Answer = rssAnswer,
                            Model = _settings.Model,
                            Timestamp = DateTime.UtcNow
                        };
                    }
                }

                // ========================================================
                // CASE 3: MULTI-CAPABILITY (2, 3, or 4 capabilities combined)
                // e.g. "Tell me about Anand Nagar and show me the upcoming events."
                // e.g. "Tell me about Anand Nagar and show me the latest 5 news."
                // e.g. "Show latest news and upcoming events."
                // e.g. "Tell me about Anand Nagar, latest news, and upcoming events."
                // ========================================================
                _logger.LogInformation($"[AI Multi-Capability] Executing {activeCapabilities} capabilities independently for User {userId}.", nameof(AIService));

                var sections = new List<(string Heading, string Content)>();

                if (intent.RequiresRag)
                {
                    var ragAnswer = await ExecuteRagQueryAsync(intent.RagQuery, maxTokens);
                    sections.Add(("Anand Nagar:", ragAnswer));
                }

                if (intent.RequiresNews)
                {
                    var newsAnswer = ExecuteNewsTool(intent.NewsCount);
                    sections.Add(($"Latest {intent.NewsCount} News:", newsAnswer));
                }

                if (intent.RequiresEvents)
                {
                    var eventsAnswer = ExecuteEventsTool(intent.EventsCount);
                    sections.Add(("Upcoming Events:", eventsAnswer));
                }

                if (intent.RequiresRssNews)
                {
                    var rssAnswer = ExecuteRssTool(intent.RssQuery, intent.RssCount);
                    sections.Add(($"RSS Feed News ({intent.RssCount} items):", rssAnswer));
                }

                var combinedResponse = new System.Text.StringBuilder();
                for (int i = 0; i < sections.Count; i++)
                {
                    combinedResponse.AppendLine(sections[i].Heading);
                    combinedResponse.AppendLine(sections[i].Content);
                    if (i < sections.Count - 1)
                    {
                        combinedResponse.AppendLine();
                    }
                }

                return new AIChatResponse
                {
                    Success = true,
                    Answer = combinedResponse.ToString().TrimEnd(),
                    Model = _settings.Model,
                    Timestamp = DateTime.UtcNow
                };
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError($"Ollama connection error: {httpEx.Message}", httpEx, nameof(AIService));
                return new AIChatResponse
                {
                    Success = false,
                    Answer = $"Could not connect to the local Ollama AI service at '{_settings.BaseUrl}'. Please verify Ollama is running on your machine (e.g. open terminal and run 'ollama run {_settings.Model}').",
                    Model = _settings.Model,
                    ErrorMessage = httpEx.Message
                };
            }
            catch (TaskCanceledException timeoutEx)
            {
                _logger.LogWarning($"Ollama request timed out: {timeoutEx.Message}", nameof(AIService));
                return new AIChatResponse
                {
                    Success = false,
                    Answer = "The AI service took too long to respond. The local model might be loading into memory or the system is busy. Please try again in a moment.",
                    Model = _settings.Model,
                    ErrorMessage = "Timeout waiting for Ollama response."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error calling Ollama: {ex.Message}", ex, nameof(AIService));
                return new AIChatResponse
                {
                    Success = false,
                    Answer = "An unexpected error occurred while communicating with the AI service.",
                    Model = _settings.Model,
                    ErrorMessage = ex.Message
                };
            }
        }

        public async Task<AIContentGenerateResponse?> GenerateContentAsync(AIContentGenerateRequest request, long userId)
        {
            if (!IsContentGenerationEnabled())
            {
                _logger.LogWarning($"AI content generation requested but IsEnableContentGeneration is false. User: {userId}", nameof(AIService));
                return new AIContentGenerateResponse
                {
                    Module = request?.Module ?? string.Empty,
                    Action = request?.Action ?? "Generate",
                    Success = false,
                    Message = "AI Content Generation is currently disabled by administrator configuration."
                };
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Module) || request.Fields == null || request.Fields.Count == 0)
            {
                _logger.LogWarning($"AI content generation request invalid (missing module or fields). User: {userId}", nameof(AIService));
                return new AIContentGenerateResponse
                {
                    Module = request?.Module ?? string.Empty,
                    Action = request?.Action ?? "Generate",
                    Success = false,
                    Message = "Module and at least one input field are required."
                };
            }

            var moduleName = request.Module.Trim();
            var actionName = string.IsNullOrWhiteSpace(request.Action) ? "Generate" : request.Action.Trim();
            var language = string.IsNullOrWhiteSpace(request.Language) ? "English" : request.Language.Trim();
            var tone = string.IsNullOrWhiteSpace(request.Tone) ? "Professional" : request.Tone.Trim();

            _logger.LogInformation($"Generic AI content generation started for User {userId}. Module: '{moduleName}', Action: '{actionName}'", nameof(AIService));

            try
            {
                var systemPrompt = BuildGenericSystemPrompt(moduleName, actionName);
                var userPrompt = BuildGenericUserPrompt(moduleName, actionName, language, tone, request.Fields, request.Instructions);

                var messages = new List<OllamaApiChatMessage>
                {
                    new OllamaApiChatMessage { Role = "system", Content = systemPrompt },
                    new OllamaApiChatMessage { Role = "user", Content = userPrompt }
                };

                var maxTokens = Math.Clamp(_settings.MaxTokens > 0 ? _settings.MaxTokens : 600, 200, 700);
                var ollamaRequest = new OllamaApiChatRequest
                {
                    Model = !string.IsNullOrWhiteSpace(_settings.Model) ? _settings.Model : "qwen2.5:0.5b",
                    Messages = messages,
                    Stream = false,
                    Format = "json",
                    Options = new Dictionary<string, object>
                    {
                        { "num_predict", maxTokens },
                        { "temperature", 0.2 },
                        { "repeat_penalty", 1.35 },
                        { "stop", new string[] { "\n  \"admin\"", "}\n" } }
                    }
                };

                var response = await _httpClient.PostAsJsonAsync("api/chat", ollamaRequest);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError($"Ollama error ({response.StatusCode}): {errorBody}", null, nameof(AIService));
                    return new AIContentGenerateResponse
                    {
                        Module = moduleName,
                        Action = actionName,
                        Success = false,
                        Message = $"Ollama returned error: {response.StatusCode}"
                    };
                }

                var result = await response.Content.ReadFromJsonAsync<OllamaApiChatResponse>();
                var rawContent = result?.Message?.Content;

                if (string.IsNullOrWhiteSpace(rawContent))
                {
                    _logger.LogWarning($"Ollama returned empty response for generic content generation. User: {userId}", nameof(AIService));
                    return new AIContentGenerateResponse
                    {
                        Module = moduleName,
                        Action = actionName,
                        Success = false,
                        Message = "AI service returned empty content."
                    };
                }

                var parsedJson = ExtractAndDeserializeDictionary(rawContent);
                if (parsedJson == null || parsedJson.Count == 0)
                {
                    _logger.LogError($"Failed to parse JSON dictionary from Ollama response: {rawContent}", null, nameof(AIService));
                    return new AIContentGenerateResponse
                    {
                        Module = moduleName,
                        Action = actionName,
                        Success = false,
                        Message = "Failed to parse structured JSON from AI output."
                    };
                }

                _logger.LogInformation($"Generic AI content generation completed successfully for User {userId}. Module: '{moduleName}'", nameof(AIService));

                return new AIContentGenerateResponse
                {
                    Module = moduleName,
                    Action = actionName,
                    Success = true,
                    Data = parsedJson,
                    Message = $"{moduleName} content generated successfully."
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected exception in GenerateContentAsync for User {userId}: {ex.Message}", ex, nameof(AIService));
                return new AIContentGenerateResponse
                {
                    Module = moduleName,
                    Action = actionName,
                    Success = false,
                    Message = $"Unexpected error: {ex.Message}"
                };
            }
        }

        public async Task<AINewsGenerateResponse?> GenerateNewsAsync(AINewsGenerateRequest request, long userId)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Title))
            {
                return null;
            }

            var genericReq = new AIContentGenerateRequest
            {
                Module = "News",
                Action = "Generate",
                Language = request.Language,
                Tone = request.Tone,
                Fields = new Dictionary<string, string>
                {
                    { "title", request.Title.Trim() },
                    { "category", request.Category ?? string.Empty },
                    { "shortDescription", request.ShortDescription ?? string.Empty }
                }
            };

            var res = await GenerateContentAsync(genericReq, userId);
            if (res == null || !res.Success || res.Data == null)
            {
                return null;
            }

            return new AINewsGenerateResponse
            {
                Title = res.Data.TryGetValue("title", out var t) && t != null ? t.ToString()! : request.Title.Trim(),
                ShortDescription = res.Data.TryGetValue("shortDescription", out var sd) && sd != null ? sd.ToString()! : string.Empty,
                Content = res.Data.TryGetValue("content", out var c) && c != null ? c.ToString()! : string.Empty,
                SeoTitle = res.Data.TryGetValue("seoTitle", out var st) && st != null ? st.ToString()! : string.Empty,
                SeoDescription = res.Data.TryGetValue("seoDescription", out var seod) && seod != null ? seod.ToString()! : string.Empty
            };
        }

        private static string BuildGenericSystemPrompt(string module, string action)
        {
            var schema = GetExpectedSchemaForModule(module);

            return "You are an AI content assistant for Anand Nagar City CMS.\n\n" +
                   $"Your job is to {action.ToLowerInvariant()} high-quality, professional CMS content for the {module} module.\n" +
                   "Always generate a comprehensive, engaging, and informative description based on the provided title and details.\n\n" +
                   "STRICT RULES:\n" +
                   "1. Fill out all text fields with meaningful, professional content based on the input.\n" +
                   "2. Return EXACTLY ONE single JSON object matching the schema below.\n" +
                   "3. Do NOT leave description or content fields empty.\n" +
                   "4. STOP immediately after outputting the closing curly brace }.\n" +
                   "5. Do NOT output duplicate fields, repeated JSON, or multiple objects.\n" +
                   "6. Do NOT use Markdown code blocks or fences (no ```json).\n" +
                   "7. Do NOT add any explanations before or after the JSON.\n\n" +
                   "EXPECTED JSON SCHEMA:\n" +
                   schema;
        }

        private static string GetExpectedSchemaForModule(string module)
        {
            switch (module.ToLowerInvariant())
            {
                case "news":
                    return "{\n  \"title\": \"news headline\",\n  \"shortDescription\": \"brief summary\",\n  \"content\": \"detailed news body article\",\n  \"seoTitle\": \"seo title\",\n  \"seoDescription\": \"seo description\"\n}";
                case "event":
                case "events":
                    return "{\n  \"title\": \"event title\",\n  \"description\": \"comprehensive event overview, highlights, and schedule\",\n  \"location\": \"event location\",\n  \"organizer\": \"event organizer\",\n  \"seoTitle\": \"seo title\",\n  \"seoDescription\": \"seo description\"\n}";
                case "page":
                case "pages":
                    return "{\n  \"title\": \"page title\",\n  \"description\": \"page summary\",\n  \"content\": \"detailed page body content\",\n  \"seoTitle\": \"seo title\",\n  \"seoDescription\": \"seo description\"\n}";
                case "product":
                case "products":
                    return "{\n  \"name\": \"product name\",\n  \"shortDescription\": \"brief summary\",\n  \"description\": \"detailed product description\",\n  \"features\": \"features list\",\n  \"seoTitle\": \"seo title\",\n  \"seoDescription\": \"seo description\"\n}";
                case "directory":
                    return "{\n  \"businessName\": \"business name\",\n  \"description\": \"detailed description\",\n  \"servicesSummary\": \"services summary\",\n  \"seoTitle\": \"seo title\",\n  \"seoDescription\": \"seo description\"\n}";
                case "banner":
                case "banners":
                    return "{\n  \"title\": \"banner title\",\n  \"subtitle\": \"banner subtitle\",\n  \"ctaText\": \"call to action text\"\n}";
                default:
                    return "{\n  \"title\": \"title\",\n  \"description\": \"detailed description\",\n  \"content\": \"detailed content\",\n  \"seoTitle\": \"seo title\",\n  \"seoDescription\": \"seo description\"\n}";
            }
        }

        private static string BuildGenericUserPrompt(string module, string action, string language, string tone, Dictionary<string, string> fields, string? instructions)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Module: {module}");
            sb.AppendLine($"Action: {action}");
            sb.AppendLine($"Language: {language}");
            sb.AppendLine($"Tone: {tone}");
            sb.AppendLine("\nInput Data:");
            foreach (var kvp in fields)
            {
                if (!string.IsNullOrWhiteSpace(kvp.Value))
                {
                    sb.AppendLine($"- {kvp.Key}: {kvp.Value}");
                }
            }
            if (!string.IsNullOrWhiteSpace(instructions))
            {
                sb.AppendLine($"\nAdditional Instructions: {instructions}");
            }
            sb.AppendLine("\nOutput ONLY the JSON object now.");
            return sb.ToString();
        }

        private static string CleanModelResponse(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return string.Empty;
            var text = content.Trim();
            var thinkStart = text.IndexOf("<think>", StringComparison.OrdinalIgnoreCase);
            if (thinkStart >= 0)
            {
                var thinkEnd = text.IndexOf("</think>", StringComparison.OrdinalIgnoreCase);
                if (thinkEnd >= 0)
                {
                    text = text.Substring(thinkEnd + 8).Trim();
                }
                else
                {
                    text = text.Substring(thinkStart + 7).Trim();
                }
            }
            return text;
        }

        private T? ExtractAndDeserializeJson<T>(string raw) where T : class
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            var clean = raw.Trim();

            // Strip markdown code fences if present
            if (clean.StartsWith("```"))
            {
                var firstLineEnd = clean.IndexOf('\n');
                if (firstLineEnd >= 0)
                {
                    clean = clean.Substring(firstLineEnd + 1);
                }
                if (clean.EndsWith("```"))
                {
                    clean = clean.Substring(0, clean.Length - 3).Trim();
                }
            }

            var startIndex = clean.IndexOf('{');
            var endIndex = clean.LastIndexOf('}');

            if (startIndex >= 0 && endIndex > startIndex)
            {
                clean = clean.Substring(startIndex, endIndex - startIndex + 1);
            }

            try
            {
                return JsonSerializer.Deserialize<T>(clean, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"JsonSerializer failed to deserialize clean string: {ex.Message}. Content: {clean}", nameof(AIService));
                return null;
            }
        }

        private Dictionary<string, object>? ExtractAndDeserializeDictionary(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            var clean = CleanModelResponse(raw);

            // Strip markdown code fences if present
            if (clean.StartsWith("```"))
            {
                var firstLineEnd = clean.IndexOf('\n');
                if (firstLineEnd >= 0)
                {
                    clean = clean.Substring(firstLineEnd + 1);
                }
                if (clean.EndsWith("```"))
                {
                    clean = clean.Substring(0, clean.Length - 3).Trim();
                }
            }

            var startIndex = clean.IndexOf('{');
            if (startIndex < 0) return null;

            // Find first balanced closing brace
            int braceCount = 0;
            bool insideQuotes = false;
            bool escaped = false;
            int firstCloseIndex = -1;

            for (int i = startIndex; i < clean.Length; i++)
            {
                char c = clean[i];
                if (escaped)
                {
                    escaped = false;
                    continue;
                }
                if (c == '\\')
                {
                    escaped = true;
                    continue;
                }
                if (c == '"')
                {
                    insideQuotes = !insideQuotes;
                    continue;
                }

                if (!insideQuotes)
                {
                    if (c == '{') braceCount++;
                    else if (c == '}')
                    {
                        braceCount--;
                        if (braceCount == 0)
                        {
                            firstCloseIndex = i;
                            break;
                        }
                    }
                }
            }

            string jsonToParse;
            if (firstCloseIndex > startIndex)
            {
                jsonToParse = clean.Substring(startIndex, firstCloseIndex - startIndex + 1);
            }
            else
            {
                var lastClose = clean.LastIndexOf('}');
                if (lastClose > startIndex)
                {
                    jsonToParse = clean.Substring(startIndex, lastClose - startIndex + 1);
                }
                else
                {
                    jsonToParse = clean.Substring(startIndex).Trim();
                    if (insideQuotes) jsonToParse += "\"";
                    jsonToParse += "}";
                }
            }

            try
            {
                using var doc = JsonDocument.Parse(jsonToParse);
                var dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    switch (prop.Value.ValueKind)
                    {
                        case JsonValueKind.String:
                            var strVal = prop.Value.GetString() ?? string.Empty;
                            if (!dict.TryGetValue(prop.Name, out var existing) || string.IsNullOrWhiteSpace(existing?.ToString()))
                            {
                                dict[prop.Name] = strVal;
                            }
                            else if (!string.IsNullOrWhiteSpace(strVal))
                            {
                                dict[prop.Name] = strVal;
                            }
                            break;
                        case JsonValueKind.Number:
                            dict[prop.Name] = prop.Value.GetDouble();
                            break;
                        case JsonValueKind.True:
                        case JsonValueKind.False:
                            dict[prop.Name] = prop.Value.GetBoolean();
                            break;
                        default:
                            dict[prop.Name] = prop.Value.ToString();
                            break;
                    }
                }
                return dict;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"JsonDocument failed to parse clean string: {ex.Message}. Attempting resilient regex key-value extraction.", nameof(AIService));

                try
                {
                    var regexDict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                    var matches = System.Text.RegularExpressions.Regex.Matches(clean, @"""([a-zA-Z0-9_-]+)""\s*:\s*""([^""\\]*(?:\\.[^""\\]*)*)""");
                    foreach (System.Text.RegularExpressions.Match m in matches)
                    {
                        var key = m.Groups[1].Value;
                        var val = System.Text.RegularExpressions.Regex.Unescape(m.Groups[2].Value);
                        if (!key.Equals("admin", StringComparison.OrdinalIgnoreCase))
                        {
                            if (!regexDict.TryGetValue(key, out var existingVal) || string.IsNullOrWhiteSpace(existingVal?.ToString()))
                            {
                                regexDict[key] = val;
                            }
                            else if (!string.IsNullOrWhiteSpace(val))
                            {
                                regexDict[key] = val;
                            }
                        }
                    }

                    if (regexDict.Count > 0 && (regexDict.ContainsKey("title") || regexDict.ContainsKey("content") || regexDict.ContainsKey("description") || regexDict.ContainsKey("shortDescription")))
                    {
                        _logger.LogInformation($"Successfully extracted {regexDict.Count} fields using resilient regex parser fallback.", nameof(AIService));
                        return regexDict;
                    }
                }
                catch (Exception regexEx)
                {
                    _logger.LogError($"Regex fallback parser also failed: {regexEx.Message}", regexEx, nameof(AIService));
                }

                return null;
            }
        }

        private static string FormatNewsFallbackAnswer(List<NewsToolResultDto> newsList)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Here are the latest {newsList.Count} published news articles:\n");
            for (int i = 0; i < newsList.Count; i++)
            {
                var n = newsList[i];
                sb.AppendLine($"{i + 1}. **{n.Title}**");
                sb.AppendLine($"   - Date: {n.Date}");
                if (!string.IsNullOrWhiteSpace(n.Source))
                {
                    sb.AppendLine($"   - Source: {n.Source}");
                }
                if (!string.IsNullOrWhiteSpace(n.Description))
                {
                    sb.AppendLine($"   - Summary: {n.Description}");
                }
                sb.AppendLine();
            }
            return sb.ToString().TrimEnd();
        }

        private async Task<ChatIntentAnalysisResult> AnalyzeIntentAsync(string message)
        {
            var result = new ChatIntentAnalysisResult
            {
                RequiresRag = false,
                RequiresNews = false,
                RequiresEvents = false,
                RequiresRssNews = false,
                NewsCount = 5,
                EventsCount = 5,
                RssCount = 5,
                RagQuery = message.Trim(),
                RssQuery = string.Empty
            };

            if (string.IsNullOrWhiteSpace(message))
            {
                return result;
            }

            var cleanMessage = message.Trim();
            bool semanticIsNews = IsNewsRelatedQuery(cleanMessage);
            bool semanticIsEvents = IsEventsRelatedQuery(cleanMessage);
            bool semanticIsKb = IsKnowledgeRelatedQuery(cleanMessage);
            bool semanticIsRss = IsRssRelatedQuery(cleanMessage);
            bool semanticIsGreeting = IsPureGreeting(cleanMessage);
            int semanticCount = ExtractCountFromPrompt(cleanMessage, 5);

            // 1. Attempt LLM/tool analysis via Ollama with JSON output
            try
            {
                var promptMessages = new List<OllamaApiChatMessage>
                {
                    new OllamaApiChatMessage
                    {
                        Role = "system",
                        Content = "You are an AI router for Anand Nagar City CMS. Analyze the user prompt and decide which capabilities are needed:\n" +
                                  "- requiresRag: boolean (true if user asks for factual information, location, history, facts, or document knowledge about Anand Nagar)\n" +
                                  "- requiresNews: boolean (true ONLY if user explicitly asks for CMS news, updates, articles, headlines, or bulletins. DO NOT set true for external RSS feeds)\n" +
                                  "- requiresEvents: boolean (true if user asks for events, programs, festivals, celebrations, schedule, or activities)\n" +
                                  "- requiresRssNews: boolean (true if user asks for RSS feeds, syndicated news, external news feeds, or imported feed headlines)\n" +
                                  "- newsCount: integer (number of news articles requested, default 5)\n" +
                                  "- eventsCount: integer (number of events requested, default 5)\n" +
                                  "- rssCount: integer (number of RSS articles requested, default 5)\n" +
                                  "- ragQuery: string (the knowledge/question part about Anand Nagar)\n" +
                                  "- rssQuery: string (optional search topic for RSS articles)\n" +
                                  "Respond ONLY in valid JSON matching: {\"requiresRag\": boolean, \"requiresNews\": boolean, \"requiresEvents\": boolean, \"requiresRssNews\": boolean, \"newsCount\": integer, \"eventsCount\": integer, \"rssCount\": integer, \"ragQuery\": string, \"rssQuery\": string}"
                    },
                    new OllamaApiChatMessage
                    {
                        Role = "user",
                        Content = cleanMessage
                    }
                };

                var analyzeRequest = new OllamaApiChatRequest
                {
                    Model = !string.IsNullOrWhiteSpace(_settings.Model) ? _settings.Model : "qwen2.5:0.5b",
                    Messages = promptMessages,
                    Format = "json",
                    Stream = false,
                    Options = new Dictionary<string, object>
                    {
                        { "num_predict", 140 },
                        { "temperature", 0.0 }
                    }
                };

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var response = await _httpClient.PostAsJsonAsync("api/chat", analyzeRequest, cts.Token);
                if (response.IsSuccessStatusCode)
                {
                    var chatResp = await response.Content.ReadFromJsonAsync<OllamaApiChatResponse>();
                    if (chatResp?.Message != null && !string.IsNullOrWhiteSpace(chatResp.Message.Content))
                    {
                        var parsed = ParseLlmIntentJson(chatResp.Message.Content);
                        if (parsed != null)
                        {
                            result.RequiresRag = parsed.RequiresRag;
                            result.RequiresNews = parsed.RequiresNews;
                            result.RequiresEvents = parsed.RequiresEvents;
                            result.RequiresRssNews = parsed.RequiresRssNews;
                            result.NewsCount = parsed.NewsCount > 0 ? parsed.NewsCount : 5;
                            result.EventsCount = parsed.EventsCount > 0 ? parsed.EventsCount : 5;
                            result.RssCount = parsed.RssCount > 0 ? parsed.RssCount : 5;
                            if (!string.IsNullOrWhiteSpace(parsed.RagQuery))
                            {
                                result.RagQuery = parsed.RagQuery.Trim();
                            }
                            if (!string.IsNullOrWhiteSpace(parsed.RssQuery))
                            {
                                result.RssQuery = parsed.RssQuery.Trim();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"LLM intent classification timed out or failed ({ex.Message}). Applying semantic analysis.", nameof(AIService));
            }

            // 2. Semantic synthesis / validation:
            // Ensure capabilities are strictly grounded by actual keywords to eliminate misrouting
            if (semanticIsGreeting && !semanticIsKb && !semanticIsNews && !semanticIsEvents && !semanticIsRss)
            {
                result.RequiresRag = false;
                result.RequiresNews = false;
                result.RequiresEvents = false;
                result.RequiresRssNews = false;
            }
            else
            {
                // RSS Feed check
                if (semanticIsRss)
                {
                    result.RequiresRssNews = true;
                    result.RssCount = semanticCount;
                    result.RssQuery = ExtractRssQueryKeyword(cleanMessage);

                    // If specifically asking for RSS/syndicated feeds and not mentioning local CMS news, prevent duplicate CMS news trigger
                    if (!cleanMessage.Contains("cms news", StringComparison.OrdinalIgnoreCase) && 
                        !cleanMessage.Contains("local news", StringComparison.OrdinalIgnoreCase) && 
                        !cleanMessage.Contains("anand nagar news", StringComparison.OrdinalIgnoreCase))
                    {
                        result.RequiresNews = false;
                    }
                }
                else
                {
                    result.RequiresRssNews = false;
                }

                // Strict rule: If message has NO news keywords, do NOT trigger news (prevents LLM confusing events with news)
                if (!semanticIsNews)
                {
                    result.RequiresNews = false;
                }
                else if (!semanticIsRss)
                {
                    result.RequiresNews = true;
                }

                // If message has events keywords, trigger events
                if (semanticIsEvents)
                {
                    result.RequiresEvents = true;
                }
                else
                {
                    result.RequiresEvents = false;
                }

                // If message has knowledge / Anand Nagar info keywords, trigger RAG
                if (semanticIsKb)
                {
                    result.RequiresRag = true;
                }

                if (semanticCount != 5)
                {
                    if (result.RequiresNews) result.NewsCount = semanticCount;
                    if (result.RequiresEvents) result.EventsCount = semanticCount;
                    if (result.RequiresRssNews) result.RssCount = semanticCount;
                }
            }

            // Strict clamping: Min 1, Max 10, Default 5
            result.NewsCount = Math.Clamp(result.NewsCount <= 0 ? 5 : result.NewsCount, 1, 10);
            result.EventsCount = Math.Clamp(result.EventsCount <= 0 ? 5 : result.EventsCount, 1, 10);
            result.RssCount = Math.Clamp(result.RssCount <= 0 ? 5 : result.RssCount, 1, 10);

            // Clean up RAG query when multiple capabilities are requested to ensure high vector similarity
            if (result.RequiresRag && (result.RequiresNews || result.RequiresEvents || result.RequiresRssNews))
            {
                result.RagQuery = ExtractKnowledgePortion(cleanMessage);
            }
            else if (result.RequiresRag && string.IsNullOrWhiteSpace(result.RagQuery))
            {
                result.RagQuery = cleanMessage;
            }

            _logger.LogInformation($"[Intent Analysis] Final Intent: RequiresRag={result.RequiresRag}, RequiresNews={result.RequiresNews}, RequiresEvents={result.RequiresEvents}, RequiresRssNews={result.RequiresRssNews}, NewsCount={result.NewsCount}, EventsCount={result.EventsCount}, RssCount={result.RssCount}, RagQuery='{result.RagQuery}', RssQuery='{result.RssQuery}'", nameof(AIService));

            return result;
        }

        private ChatIntentAnalysisResult? ParseLlmIntentJson(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return null;

            try
            {
                var clean = CleanModelResponse(content).Trim();
                var startIdx = clean.IndexOf('{');
                var endIdx = clean.LastIndexOf('}');
                if (startIdx >= 0 && endIdx > startIdx)
                {
                    clean = clean.Substring(startIdx, endIdx - startIdx + 1);
                }

                using var doc = JsonDocument.Parse(clean);
                var root = doc.RootElement;

                var result = new ChatIntentAnalysisResult();
                if (root.TryGetProperty("requiresRag", out var ragProp))
                {
                    result.RequiresRag = ragProp.ValueKind == JsonValueKind.True;
                }
                if (root.TryGetProperty("requiresNews", out var newsProp))
                {
                    result.RequiresNews = newsProp.ValueKind == JsonValueKind.True;
                }
                if (root.TryGetProperty("requiresEvents", out var eventsProp))
                {
                    result.RequiresEvents = eventsProp.ValueKind == JsonValueKind.True;
                }
                if (root.TryGetProperty("requiresRssNews", out var rssProp))
                {
                    result.RequiresRssNews = rssProp.ValueKind == JsonValueKind.True;
                }
                if (root.TryGetProperty("newsCount", out var countProp))
                {
                    if (countProp.ValueKind == JsonValueKind.Number && countProp.TryGetInt32(out var parsedCount))
                    {
                        result.NewsCount = parsedCount;
                    }
                    else if (countProp.ValueKind == JsonValueKind.String && int.TryParse(countProp.GetString(), out var strCount))
                    {
                        result.NewsCount = strCount;
                    }
                }
                if (root.TryGetProperty("eventsCount", out var evCountProp))
                {
                    if (evCountProp.ValueKind == JsonValueKind.Number && evCountProp.TryGetInt32(out var parsedEvCount))
                    {
                        result.EventsCount = parsedEvCount;
                    }
                    else if (evCountProp.ValueKind == JsonValueKind.String && int.TryParse(evCountProp.GetString(), out var strEvCount))
                    {
                        result.EventsCount = strEvCount;
                    }
                }
                if (root.TryGetProperty("rssCount", out var rssCountProp))
                {
                    if (rssCountProp.ValueKind == JsonValueKind.Number && rssCountProp.TryGetInt32(out var parsedRssCount))
                    {
                        result.RssCount = parsedRssCount;
                    }
                    else if (rssCountProp.ValueKind == JsonValueKind.String && int.TryParse(rssCountProp.GetString(), out var strRssCount))
                    {
                        result.RssCount = strRssCount;
                    }
                }
                if (root.TryGetProperty("ragQuery", out var queryProp))
                {
                    result.RagQuery = queryProp.GetString() ?? string.Empty;
                }
                if (root.TryGetProperty("rssQuery", out var rssQueryProp))
                {
                    result.RssQuery = rssQueryProp.GetString() ?? string.Empty;
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Failed to parse LLM intent JSON: {ex.Message}", nameof(AIService));
                return null;
            }
        }

        private async Task<string> ExecuteRagQueryAsync(string ragQuery, int maxTokens)
        {
            var cleanQuery = string.IsNullOrWhiteSpace(ragQuery) ? "Anand Nagar" : ragQuery.Trim();
            _logger.LogInformation($"[RAG Search] Querying Knowledge Base for: '{cleanQuery}'", nameof(AIService));

            var ragChunks = await _knowledgeBaseService.SearchSimilarChunksAsync(cleanQuery, topK: 3, minSimilarity: 0.50);

            if (ragChunks == null || ragChunks.Count == 0)
            {
                _logger.LogInformation("[RAG Search] No matching knowledge chunks found >= 0.50 similarity.", nameof(AIService));
                return "I couldn't find this information in the official Anand Nagar City knowledge base.";
            }

            _logger.LogInformation($"[RAG Search] Found {ragChunks.Count} relevant chunks (Top match: {ragChunks[0].SimilarityScore:P0}). Grounding prompt...", nameof(AIService));

            var contextBuilder = new System.Text.StringBuilder();
            contextBuilder.AppendLine("You are Maahi, the official AI assistant for Anand Nagar City.");
            contextBuilder.AppendLine("Answer the user's question accurately, politely, and STRICTLY based ONLY on the following verified reference documents from the Anand Nagar City Knowledge Base.");
            contextBuilder.AppendLine("Do NOT hallucinate, assume, or bring in external knowledge, districts, states, or world trivia. If the context does not contain enough information, state: \"I couldn't find this information in the official Anand Nagar City knowledge base.\"");
            contextBuilder.AppendLine();
            contextBuilder.AppendLine("=== ANAND NAGAR CITY KNOWLEDGE BASE CONTEXT ===");
            foreach (var c in ragChunks)
            {
                contextBuilder.AppendLine($"[Document: {c.DocumentTitle} - Chunk #{c.ChunkIndex} | Relevance: {c.SimilarityScore:P0}]");
                contextBuilder.AppendLine(c.Content);
                contextBuilder.AppendLine();
            }
            contextBuilder.AppendLine("================================================");

            var messages = new List<OllamaApiChatMessage>
            {
                new OllamaApiChatMessage { Role = "system", Content = contextBuilder.ToString() },
                new OllamaApiChatMessage { Role = "user", Content = cleanQuery }
            };

            var ollamaRequest = new OllamaApiChatRequest
            {
                Model = !string.IsNullOrWhiteSpace(_settings.Model) ? _settings.Model : "qwen2.5:0.5b",
                Messages = messages,
                Stream = false,
                Options = new Dictionary<string, object>
                {
                    { "num_predict", maxTokens },
                    { "temperature", 0.0 }
                }
            };

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/chat", ollamaRequest);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<OllamaApiChatResponse>();
                    if (result?.Message != null && !string.IsNullOrWhiteSpace(result.Message.Content))
                    {
                        var cleanAnswer = CleanModelResponse(result.Message.Content).Trim();
                        if (!string.IsNullOrWhiteSpace(cleanAnswer))
                        {
                            return cleanAnswer;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[RAG Grounding] Ollama synthesis failed: {ex.Message}. Returning top chunk content.", nameof(AIService));
            }

            return ragChunks[0].Content;
        }

        private string ExecuteNewsTool(int count)
        {
            int safeCount = count <= 0 ? 5 : Math.Clamp(count, 1, 10);
            _logger.LogInformation($"[AI Tool Execution] Calling GetLatestNewsForTool(count={safeCount})", nameof(AIService));

            List<NewsToolResultDto> newsList;
            try
            {
                newsList = _newsService.GetLatestNewsForTool(safeCount);
            }
            catch (Exception ex)
            {
                _logger.LogError("[AI Tool Execution] Failed to retrieve news records", ex, nameof(AIService));
                return "An error occurred while retrieving news articles from the CMS database.";
            }

            if (newsList == null || newsList.Count == 0)
            {
                _logger.LogInformation("[AI Tool Execution] No published news found.", nameof(AIService));
                return "No published news was found.";
            }

            return FormatNewsSection(newsList);
        }

        private static string FormatNewsSection(List<NewsToolResultDto> newsList)
        {
            if (newsList == null || newsList.Count == 0)
            {
                return "No published news was found.";
            }

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < newsList.Count; i++)
            {
                var n = newsList[i];
                sb.AppendLine($"{i + 1}. **{n.Title}**");
                if (!string.IsNullOrWhiteSpace(n.Date))
                {
                    sb.AppendLine($"   - Date: {n.Date}");
                }
                if (!string.IsNullOrWhiteSpace(n.Source))
                {
                    sb.AppendLine($"   - Source: {n.Source}");
                }
                if (!string.IsNullOrWhiteSpace(n.Description))
                {
                    sb.AppendLine($"   - Summary: {n.Description}");
                }
                if (i < newsList.Count - 1)
                {
                    sb.AppendLine();
                }
            }
            return sb.ToString().TrimEnd();
        }

        private List<EventListItemDto> GetUpcomingEventsFromService(int count)
        {
            int safeCount = count <= 0 ? 5 : Math.Clamp(count, 1, 10);
            try
            {
                var allEvents = _eventService.GetAllEvents(null, null, null);
                if (allEvents == null || allEvents.Count == 0)
                {
                    return new List<EventListItemDto>();
                }

                var today = DateTime.Today;
                var upcoming = allEvents
                    .Where(e => e.IsActive && (string.Equals(e.Status, "Upcoming", StringComparison.OrdinalIgnoreCase) || e.EventDate.Date >= today))
                    .OrderBy(e => e.EventDate)
                    .Take(safeCount)
                    .ToList();

                if (upcoming.Count == 0)
                {
                    upcoming = allEvents
                        .Where(e => e.IsActive)
                        .OrderByDescending(e => e.EventDate)
                        .Take(safeCount)
                        .ToList();
                }

                return upcoming;
            }
            catch (Exception ex)
            {
                _logger.LogError("[AI Tool Execution] Failed to retrieve events records", ex, nameof(AIService));
                return new List<EventListItemDto>();
            }
        }

        private string ExecuteEventsTool(int count)
        {
            int safeCount = count <= 0 ? 5 : Math.Clamp(count, 1, 10);
            _logger.LogInformation($"[AI Tool Execution] Calling GetUpcomingEventsFromService(count={safeCount})", nameof(AIService));

            var eventsList = GetUpcomingEventsFromService(safeCount);
            if (eventsList == null || eventsList.Count == 0)
            {
                _logger.LogInformation("[AI Tool Execution] No upcoming events found.", nameof(AIService));
                return "No upcoming events were found in Anand Nagar City.";
            }

            return FormatEventsSection(eventsList);
        }

        private static string FormatEventsFallbackAnswer(List<EventListItemDto> eventsList)
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Here are the upcoming events scheduled in Anand Nagar City:\n");
            sb.AppendLine(FormatEventsSection(eventsList));
            return sb.ToString().TrimEnd();
        }

        private static string FormatEventsSection(List<EventListItemDto> eventsList)
        {
            if (eventsList == null || eventsList.Count == 0)
            {
                return "No upcoming events were found in Anand Nagar City.";
            }

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < eventsList.Count; i++)
            {
                var ev = eventsList[i];
                sb.AppendLine($"{i + 1}. **{ev.Title}**");
                sb.AppendLine($"   - Date: {ev.EventDate:dd MMM yyyy}");
                if (!string.IsNullOrWhiteSpace(ev.StartTime))
                {
                    var timeStr = !string.IsNullOrWhiteSpace(ev.EndTime) ? $"{ev.StartTime} - {ev.EndTime}" : ev.StartTime;
                    sb.AppendLine($"   - Time: {timeStr}");
                }
                if (!string.IsNullOrWhiteSpace(ev.Location))
                {
                    sb.AppendLine($"   - Location: {ev.Location}");
                }
                if (!string.IsNullOrWhiteSpace(ev.Category))
                {
                    sb.AppendLine($"   - Category: {ev.Category}");
                }
                if (!string.IsNullOrWhiteSpace(ev.Description))
                {
                    sb.AppendLine($"   - Details: {ev.Description}");
                }
                if (i < eventsList.Count - 1)
                {
                    sb.AppendLine();
                }
            }
            return sb.ToString().TrimEnd();
        }

        private async Task<AIChatResponse> ExecuteGeneralChatAsync(AIChatRequest request, int maxTokens)
        {
            var messages = new List<OllamaApiChatMessage>
            {
                new OllamaApiChatMessage { Role = "system", Content = SystemPrompt }
            };

            if (_settings.SendHistory && request.History != null && request.History.Count > 0)
            {
                var recentHistory = request.History.Count > 3
                    ? request.History.GetRange(request.History.Count - 3, 3)
                    : request.History;

                foreach (var h in recentHistory)
                {
                    if (!string.IsNullOrWhiteSpace(h.Content))
                    {
                        messages.Add(new OllamaApiChatMessage
                        {
                            Role = h.Role?.ToLowerInvariant() == "assistant" ? "assistant" : "user",
                            Content = h.Content
                        });
                    }
                }
            }

            messages.Add(new OllamaApiChatMessage
            {
                Role = "user",
                Content = request.Message.Trim()
            });

            var ollamaRequest = new OllamaApiChatRequest
            {
                Model = !string.IsNullOrWhiteSpace(_settings.Model) ? _settings.Model : "qwen2.5:0.5b",
                Messages = messages,
                Stream = false,
                Options = new Dictionary<string, object>
                {
                    { "num_predict", maxTokens },
                    { "temperature", 0.0 }
                }
            };

            var response = await _httpClient.PostAsJsonAsync("api/chat", ollamaRequest);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                return new AIChatResponse
                {
                    Success = false,
                    Answer = $"Ollama responded with status code {(int)response.StatusCode}.",
                    Model = _settings.Model,
                    ErrorMessage = errorBody
                };
            }

            var result = await response.Content.ReadFromJsonAsync<OllamaApiChatResponse>();
            if (result?.Message != null && !string.IsNullOrWhiteSpace(result.Message.Content))
            {
                return new AIChatResponse
                {
                    Success = true,
                    Answer = CleanModelResponse(result.Message.Content),
                    Model = result.Model ?? _settings.Model,
                    Timestamp = DateTime.UtcNow
                };
            }

            return new AIChatResponse
            {
                Success = false,
                Answer = "Received empty response from local Ollama service.",
                Model = _settings.Model,
                ErrorMessage = "Empty answer from Ollama."
            };
        }

        private static bool IsNewsRelatedQuery(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            var lower = message.ToLowerInvariant();
            
            bool hasNewsWord = System.Text.RegularExpressions.Regex.IsMatch(
                lower,
                @"\b(news|samachar|article|articles|headline|headlines|bulletin|bulletins|press release)\b"
            );

            if (hasNewsWord) return true;

            if (lower.Contains("latest update") && !lower.Contains("event"))
            {
                return true;
            }

            return false;
        }

        private static bool IsEventsRelatedQuery(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            var lower = message.ToLowerInvariant();
            return System.Text.RegularExpressions.Regex.IsMatch(
                lower,
                @"\b(event|events|karyakram|program|programs|celebration|celebrations|festival|festivals|gathering|schedule|exhibition|activity|activities)\b"
            );
        }

        private static bool IsKnowledgeRelatedQuery(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            var lower = message.ToLowerInvariant();
            return lower.Contains("anand nagar") ||
                   lower.Contains("located") ||
                   lower.Contains("where is") ||
                   lower.Contains("what is") ||
                   lower.Contains("tell me about") ||
                   lower.Contains("give me information") ||
                   lower.Contains("information about") ||
                   lower.Contains("history") ||
                   lower.Contains("population") ||
                   lower.Contains("overview") ||
                   lower.Contains("smart city") ||
                   lower.Contains("details") ||
                   lower.Contains("city") ||
                   lower.Contains("district") ||
                   lower.Contains("document") ||
                   lower.Contains("knowledge");
        }

        private static bool IsPureGreeting(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            var trimmed = message.Trim();
            return System.Text.RegularExpressions.Regex.IsMatch(
                trimmed,
                @"^(hello|hi|hey|good\s+(morning|afternoon|evening)|how\s+are\s+you)[\s\?!.]*$",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            );
        }

        private static string ExtractKnowledgePortion(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return message;

            var cleaned = System.Text.RegularExpressions.Regex.Replace(
                message,
                @"(?i)\s*(and\s+)?(show|give|get|tell)?\s*(me\s+)?(the\s+)?(latest|recent|upcoming|published)?\s*(\d+)?\s*(news|updates?|articles?|headlines?|events?|programs?|celebrations?|karyakram)[.?!]*",
                string.Empty
            );

            cleaned = cleaned.Trim(' ', ',', ';', '.', '?', '!');
            return string.IsNullOrWhiteSpace(cleaned) ? message : cleaned;
        }

        private string ExecuteRssTool(string? query, int count)
        {
            int safeCount = count <= 0 ? 5 : Math.Clamp(count, 1, 10);
            _logger.LogInformation($"[AI Tool Execution] Calling GetRssNewsForTool(query='{query}', count={safeCount})", nameof(AIService));

            try
            {
                var rssService = _serviceProvider.GetService<IRssFeedService>();
                if (rssService == null)
                {
                    _logger.LogWarning("[AI Tool Execution] IRssFeedService not registered or unavailable.", nameof(AIService));
                    return "RSS Feed service is currently unavailable.";
                }

                var articles = rssService.GetRssNewsForTool(query, safeCount, null);
                if (articles == null || articles.Count == 0)
                {
                    return !string.IsNullOrWhiteSpace(query)
                        ? $"No syndicated RSS news articles found matching '{query}'."
                        : "No syndicated RSS news articles were found in the database. You can add and fetch feeds in the RSS Feeds admin section.";
                }

                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"Here are the latest {articles.Count} syndicated RSS news feed articles:\n");
                for (int i = 0; i < articles.Count; i++)
                {
                    var a = articles[i];
                    sb.AppendLine($"{i + 1}. **{a.Title}**");
                    if (!string.IsNullOrWhiteSpace(a.Source))
                    {
                        sb.AppendLine($"   - Source: {a.Source}");
                    }
                    if (!string.IsNullOrWhiteSpace(a.Date))
                    {
                        sb.AppendLine($"   - Published: {a.Date}");
                    }
                    if (!string.IsNullOrWhiteSpace(a.Summary))
                    {
                        sb.AppendLine($"   - Summary: {a.Summary}");
                    }
                    if (!string.IsNullOrWhiteSpace(a.OriginalUrl))
                    {
                        sb.AppendLine($"   - Link: [Original Article]({a.OriginalUrl})");
                    }
                    if (i < articles.Count - 1)
                    {
                        sb.AppendLine();
                    }
                }
                return sb.ToString().TrimEnd();
            }
            catch (Exception ex)
            {
                _logger.LogError($"[AI Tool Execution] Error executing RSS tool: {ex.Message}", ex, nameof(AIService));
                return "An error occurred while retrieving RSS feed articles.";
            }
        }

        private static bool IsRssRelatedQuery(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            var lower = message.ToLowerInvariant();
            return System.Text.RegularExpressions.Regex.IsMatch(
                lower,
                @"\b(rss|feed|feeds|syndicat\w+|external news|rss news|imported news|feed headlines|world news|national news)\b"
            );
        }

        private static string ExtractRssQueryKeyword(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return string.Empty;

            var cleaned = System.Text.RegularExpressions.Regex.Replace(
                message,
                @"(?i)\b(show|give|get|tell|fetch|me|the|latest|recent|upcoming|published|\d+|rss|feeds?|syndicated|external|news|articles?|headlines?|about|for|from|on)\b",
                string.Empty
            );

            cleaned = cleaned.Trim(' ', ',', ';', '.', '?', '!', '"', '\'');
            return cleaned.Length >= 2 ? cleaned : string.Empty;
        }

        private static int ExtractCountFromPrompt(string message, int defaultCount = 5)
        {
            if (string.IsNullOrWhiteSpace(message)) return defaultCount;
            var match = System.Text.RegularExpressions.Regex.Match(message, @"\b(\d+)\b");
            if (match.Success && int.TryParse(match.Groups[1].Value, out var num))
            {
                return num;
            }
            return defaultCount;
        }
    }
}
