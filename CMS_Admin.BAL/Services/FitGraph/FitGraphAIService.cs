using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.DAL.Repositories.FitGraph;
using CMS_Admin.Models;
using CMS_Admin.Models.FitGraph;

namespace CMS_Admin.BAL.Services.FitGraph
{
    public class FitGraphAIService : IFitGraphAIService
    {
        private readonly IFitGraphAIDal _aiDal;
        private readonly IFitGraphCatalogueDal _catalogueDal;
        private readonly HttpClient _httpClient;
        private readonly AISettings _aiSettings;
        private readonly IFileLoggerService _logger;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private static readonly (string[] Keywords, string Category)[] CategoryMap =
        {
            (new[] { "accessory", "accessories", "charger", "cable", "dock", "adapter", "keyboard", "mouse" }, "Accessories"),
            (new[] { "laptop", "laptops", "notebook", "ultrabook", "macbook" }, "Laptops"),
            (new[] { "phone", "phones", "smartphone", "smartphones", "mobile", "iphone" }, "Smartphones"),
            (new[] { "headphone", "headphones", "earphone", "earbuds", "audio", "speaker", "speakers", "mic" }, "Audio"),
            (new[] { "watch", "smartwatch", "wearable", "wearables", "fitness band" }, "Wearables"),
            (new[] { "camera", "cameras", "dslr", "mirrorless", "lens" }, "Cameras"),
            (new[] { "gaming", "console", "controller", "gpu", "rtx" }, "Gaming"),
            (new[] { "smart home", "home automation", "hub", "alexa", "thermostat" }, "Home Automation"),
            (new[] { "router", "wifi", "wi-fi", "mesh", "networking" }, "Networking"),
            (new[] { "ssd", "storage", "hard drive", "nvme", "pendrive" }, "Storage")
        };

        public FitGraphAIService(
            IFitGraphAIDal aiDal,
            IFitGraphCatalogueDal catalogueDal,
            HttpClient httpClient,
            IOptions<AISettings> aiSettings,
            IFileLoggerService logger)
        {
            _aiDal = aiDal;
            _catalogueDal = catalogueDal;
            _httpClient = httpClient;
            _aiSettings = aiSettings.Value;
            _logger = logger;
        }

        public async Task<AIStudioChatResponse> ChatAsync(AIStudioChatRequest request, long? customerId, string sessionKey, CancellationToken ct = default)
        {
            var message = request.Message.Trim();
            var conversationId = request.ConversationId ?? 0;

            if (conversationId <= 0)
            {
                var title = message.Length > 60 ? message[..60] + "..." : message;
                conversationId = _aiDal.CreateConversation(customerId, sessionKey, title);
            }

            // 1. Extract structured shopping intent (preserving PreviousIntent for follow-ups)
            var intent = ExtractIntent(message, request.PreviousIntent);
            var intentJson = JsonSerializer.Serialize(intent, JsonOpts);

            // Save user message
            _aiDal.InsertMessage(conversationId, "user", message, null, intentJson, message.Length > 60 ? message[..60] + "..." : message);

            // 2. Query actual SQL Server database using parameterized stored procedure
            var matched = _aiDal.SearchProductsForIntent(
                categoryKeyword: intent.Category,
                brandKeyword: intent.Brand,
                maxBudget: intent.Budget,
                searchKeyword: intent.SearchKeyword,
                specKeyword: intent.SpecKeyword,
                sortBy: intent.SortBy,
                topCount: 6
            );

            var exactMatchFound = matched.Count > 0;
            var alternatives = new List<AIStudioProductDto>();

            // If exact filters returned 0 rows, fetch honest database alternatives (e.g. same category without brand/budget)
            if (!exactMatchFound && (!string.IsNullOrWhiteSpace(intent.Category) || intent.Budget.HasValue || !string.IsNullOrWhiteSpace(intent.Brand)))
            {
                alternatives = _aiDal.SearchProductsForIntent(
                    categoryKeyword: intent.Category,
                    brandKeyword: null,
                    maxBudget: null,
                    searchKeyword: null,
                    specKeyword: null,
                    sortBy: intent.Budget.HasValue ? "price_asc" : "relevance",
                    topCount: 4
                );
            }

            // Enrich retrieved products with grounded match explanations
            foreach (var p in matched)
            {
                p.IsRecommendedMatch = true;
                p.MatchExplanation = BuildProductMatchExplanation(p, intent);
            }

            foreach (var alt in alternatives)
            {
                alt.IsRecommendedMatch = false;
                alt.MatchExplanation = "Alternative in your selected category from live inventory.";
            }

            // 3. Build grounded explanation (Ollama if available, deterministic fallback otherwise)
            var (assistantText, usedOllama) = await BuildGroundedResponseAsync(message, intent, matched, alternatives, ct);

            // 4. Persist assistant message + grounding references
            var allGround = matched.Count > 0 ? matched : alternatives;
            var groundingJson = allGround.Count > 0 ? JsonSerializer.Serialize(allGround, JsonOpts) : null;
            _aiDal.InsertMessage(conversationId, "assistant", assistantText, groundingJson, intentJson, null);

            return new AIStudioChatResponse
            {
                ConversationId = conversationId,
                ConversationTitle = message.Length > 60 ? message[..60] + "..." : message,
                AssistantMessage = assistantText,
                ExtractedIntent = intent,
                Products = matched,
                AlternativeProducts = alternatives,
                UsedOllama = usedOllama,
                ExactMatchFound = exactMatchFound,
                TimestampUtc = DateTime.UtcNow
            };
        }

        public List<AIConversationSummaryDto> GetConversations(long? customerId, string? sessionKey)
            => _aiDal.GetConversations(customerId, sessionKey);

        public List<AIMessageDto> GetMessages(long conversationId, long? customerId, string? sessionKey)
            => _aiDal.GetMessages(conversationId, customerId, sessionKey);

        public void DeleteConversation(long conversationId, long? customerId, string? sessionKey)
            => _aiDal.DeleteConversation(conversationId, customerId, sessionKey);

        private ExtractedShoppingIntent ExtractIntent(string message, ExtractedShoppingIntent? prev)
        {
            var lower = message.ToLowerInvariant();
            var intent = new ExtractedShoppingIntent
            {
                Intent = "product_discovery",
                SortBy = "relevance"
            };

            // Detect category
            foreach (var (keywords, cat) in CategoryMap)
            {
                if (keywords.Any(k => Regex.IsMatch(lower, $@"\b{Regex.Escape(k)}\b")))
                {
                    intent.Category = cat;
                    break;
                }
            }

            // Detect budget: "under ₹80,000", "below 60000", "under 70k", "within 50,000"
            var budgetMatch = Regex.Match(lower, @"(?:under|below|within|max|upto|up to|less than)\s*[^\d\r\n]{0,6}(\d[\d,]*)(k)?");
            if (budgetMatch.Success)
            {
                var rawNum = budgetMatch.Groups[1].Value.Replace(",", "");
                if (decimal.TryParse(rawNum, out var val))
                {
                    if (budgetMatch.Groups[2].Success) val *= 1000m;
                    intent.Budget = val;
                    intent.SortBy = "price_desc";
                }
            }

            // Detect RAM requirement
            var ramMatch = Regex.Match(lower, @"(\d{1,3})\s*gb\s*(?:ram|memory)?");
            if (ramMatch.Success && int.TryParse(ramMatch.Groups[1].Value, out var ramGb))
            {
                intent.MinimumRamGB = ramGb;
                intent.SpecKeyword = $"{ramGb} GB";
            }

            // Detect Use Case
            if (lower.Contains(".net") || lower.Contains("visual studio") || lower.Contains("sql server"))
                intent.UseCase = "DotNetDevelopment";
            else if (lower.Contains("coding") || lower.Contains("programming") || lower.Contains("developer"))
                intent.UseCase = "Programming";
            else if (lower.Contains("gaming"))
                intent.UseCase = "Gaming";
            else if (lower.Contains("photography") || lower.Contains("photo"))
                intent.UseCase = "Photography";
            else if (lower.Contains("meeting") || lower.Contains("office"))
                intent.UseCase = "OfficeMeetings";

            if (lower.Contains("compare") || lower.Contains("which one is better") || lower.Contains("better for"))
            {
                intent.IsComparison = true;
                intent.Intent = "product_comparison";
            }

            // Detect Brand from DB brands + common retail brands
            var dbBrands = _catalogueDal.GetBrands().Select(b => b.BrandName).ToList();
            var knownBrands = dbBrands.Concat(new[] { "HP", "Dell", "Lenovo", "Apple", "Samsung", "Sony", "ASUS" }).Distinct(StringComparer.OrdinalIgnoreCase);
            foreach (var b in knownBrands)
            {
                if (Regex.IsMatch(lower, $@"\b{Regex.Escape(b.ToLowerInvariant())}\b"))
                {
                    intent.Brand = b;
                    break;
                }
            }

            // Follow-up context preservation if no new category was explicitly named
            var isFollowUpPhrase = lower.StartsWith("show only") || lower.StartsWith("only ") || lower.Contains("which one") ||
                                   lower.Contains("with ") || lower.Contains("below ") || lower.Contains("under ") ||
                                   intent.IsComparison;

            if (prev != null && intent.Category == null && isFollowUpPhrase)
            {
                intent.IsFollowUp = true;
                intent.Category = prev.Category;
                intent.UseCase ??= prev.UseCase;
                intent.Budget ??= prev.Budget;
                intent.Brand ??= prev.Brand;
                intent.MinimumRamGB ??= prev.MinimumRamGB;
                intent.SpecKeyword ??= prev.SpecKeyword;
            }

            // Use explicit SKU or fallback keyword only when neither category nor brand was matched
            if (intent.Category == null && intent.Brand == null)
            {
                var words = Regex.Matches(lower, @"[a-z0-9\-]{3,}")
                    .Select(m => m.Value)
                    .Where(w => !new[] { "want", "need", "show", "find", "suggest", "best", "with", "for", "under", "below", "only", "which", "products", "options" }.Contains(w))
                    .ToList();
                if (words.Count > 0)
                {
                    intent.SearchKeyword = words.FirstOrDefault();
                }
            }

            return intent;
        }

        private static string BuildProductMatchExplanation(AIStudioProductDto p, ExtractedShoppingIntent intent)
        {
            var reasons = new List<string> { $"Matches {p.CategoryName}" };
            if (!string.IsNullOrWhiteSpace(p.BrandName)) reasons.Add($"Brand: {p.BrandName}");
            if (intent.Budget.HasValue) reasons.Add($"Within budget (₹{p.Price:N0} ≤ ₹{intent.Budget.Value:N0})");
            if (p.StockQuantity > 0) reasons.Add($"{p.StockQuantity} in stock");
            else reasons.Add("Currently out of stock");
            return string.Join(" • ", reasons);
        }

        private async Task<(string Text, bool UsedOllama)> BuildGroundedResponseAsync(
            string userMessage,
            ExtractedShoppingIntent intent,
            List<AIStudioProductDto> matched,
            List<AIStudioProductDto> alternatives,
            CancellationToken ct)
        {
            if (matched.Count == 0 && alternatives.Count == 0)
            {
                return ("I searched the live product database, and there are currently no products matching those exact criteria. Try clearing a brand/spec filter or asking for another category.", false);
            }

            var deterministic = BuildDeterministicSummary(intent, matched, alternatives);

            if (!_aiSettings.IsEnableAI || string.IsNullOrWhiteSpace(_aiSettings.BaseUrl))
            {
                return (deterministic, false);
            }

            try
            {
                var candidates = (matched.Count > 0 ? matched : alternatives).Take(4).Select(p => new
                {
                    p.ProductId,
                    p.Sku,
                    p.ProductName,
                    p.CategoryName,
                    p.BrandName,
                    p.Price,
                    p.StockQuantity,
                    p.IsVerified,
                    p.Processor,
                    p.Ram,
                    p.Storage
                });

                var systemPrompt =
                    "You are FitGraph AI Shopping Assistant. Write 2-3 short, friendly plain-English sentences recommending the best matching products from the provided list. " +
                    "NEVER output JSON, curly braces {}, code blocks ```, or raw field names. " +
                    "NEVER invent prices, stock, specifications, or product names. If Processor/RAM/Storage is null, say detailed specs are not listed in the catalogue.";

                var payload = new
                {
                    model = _aiSettings.Model,
                    stream = false,
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = $"User request: {userMessage}\nExactMatchFound: {matched.Count > 0}\nDatabaseProducts: {JsonSerializer.Serialize(candidates, JsonOpts)}" }
                    }
                };

                using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                cts.CancelAfter(TimeSpan.FromSeconds(8));

                var url = $"{_aiSettings.BaseUrl.TrimEnd('/')}/api/chat";
                using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
                using var resp = await _httpClient.PostAsync(url, content, cts.Token);
                if (!resp.IsSuccessStatusCode)
                {
                    return (deterministic, false);
                }

                var raw = await resp.Content.ReadAsStringAsync(cts.Token);
                using var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.TryGetProperty("message", out var msgEl) &&
                    msgEl.TryGetProperty("content", out var contentEl))
                {
                    var aiText = contentEl.GetString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(aiText) &&
                        !aiText.Contains("```", StringComparison.Ordinal) &&
                        !aiText.Contains('{') &&
                        !aiText.Contains("\"productId\"", StringComparison.OrdinalIgnoreCase))
                    {
                        return (aiText, true);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Ollama unavailable or timed out in FitGraphAIService, using grounded SQL fallback: {ex.Message}", nameof(FitGraphAIService));
            }

            return (deterministic, false);
        }

        private static string BuildDeterministicSummary(
            ExtractedShoppingIntent intent,
            List<AIStudioProductDto> matched,
            List<AIStudioProductDto> alternatives)
        {
            if (matched.Count == 0)
            {
                var missingDesc = new List<string>();
                if (!string.IsNullOrWhiteSpace(intent.Brand)) missingDesc.Add($"brand '{intent.Brand}'");
                if (!string.IsNullOrWhiteSpace(intent.SpecKeyword)) missingDesc.Add($"spec '{intent.SpecKeyword}'");
                if (intent.Budget.HasValue) missingDesc.Add($"budget under ₹{intent.Budget.Value:N0}");

                var criteria = missingDesc.Count > 0 ? string.Join(", ", missingDesc) : "your exact filters";
                return $"No exact database matches were found for {criteria}. Here are {alternatives.Count} related product(s) from our live {intent.Category ?? "catalogue"} inventory.";
            }

            if (intent.IsComparison)
            {
                var top = matched.Take(3).Select(p => $"{p.ProductName} (₹{p.Price:N0}, Stock: {p.StockQuantity})");
                return $"Here is a comparison of {matched.Count} matching database product(s): {string.Join("; ", top)}. Note: detailed CPU/RAM fields not listed in the catalogue are marked as not specified.";
            }

            return $"Found {matched.Count} matching product(s) in our live database" +
                   (intent.Category != null ? $" under {intent.Category}" : "") +
                   (intent.Budget.HasValue ? $" within ₹{intent.Budget.Value:N0}" : "") +
                   ". Review each card below for verified price, stock, and specifications.";
        }
    }
}
