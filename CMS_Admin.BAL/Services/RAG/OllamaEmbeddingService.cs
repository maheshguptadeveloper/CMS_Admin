using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services.RAG
{
    public class OllamaEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly RagSettings _settings;
        private readonly IFileLoggerService _logger;

        private class OllamaEmbeddingLegacyRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; set; } = string.Empty;

            [JsonPropertyName("prompt")]
            public string Prompt { get; set; } = string.Empty;
        }

        private class OllamaEmbeddingLegacyResponse
        {
            [JsonPropertyName("embedding")]
            public float[]? Embedding { get; set; }
        }

        private class OllamaEmbedBatchRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; set; } = string.Empty;

            [JsonPropertyName("input")]
            public List<string> Input { get; set; } = new();
        }

        private class OllamaEmbedBatchResponse
        {
            [JsonPropertyName("model")]
            public string? Model { get; set; }

            [JsonPropertyName("embeddings")]
            public List<float[]>? Embeddings { get; set; }
        }

        public OllamaEmbeddingService(
            HttpClient httpClient,
            IOptions<RagSettings> ragOptions,
            IFileLoggerService logger)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _settings = ragOptions?.Value ?? new RagSettings();
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            var baseUrl = !string.IsNullOrWhiteSpace(_settings.OllamaBaseUrl)
                ? _settings.OllamaBaseUrl.TrimEnd('/')
                : "http://localhost:11434";

            if (_httpClient.BaseAddress == null)
            {
                _httpClient.BaseAddress = new Uri(baseUrl);
            }
        }

        public string GetModelName()
        {
            return string.IsNullOrWhiteSpace(_settings.EmbeddingModel) 
                ? "nomic-embed-text" 
                : _settings.EmbeddingModel.Trim();
        }

        public async Task<float[]?> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return null;
            }

            var model = GetModelName();

            try
            {
                var requestBody = new OllamaEmbeddingLegacyRequest
                {
                    Model = model,
                    Prompt = text
                };

                using var response = await _httpClient.PostAsJsonAsync("/api/embeddings", requestBody, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<OllamaEmbeddingLegacyResponse>(cancellationToken: cancellationToken);
                    if (result?.Embedding != null && result.Embedding.Length > 0)
                    {
                        return result.Embedding;
                    }
                }

                // Fallback to /api/embed if /api/embeddings returned non-success
                var batchReq = new OllamaEmbedBatchRequest
                {
                    Model = model,
                    Input = new List<string> { text }
                };

                using var batchResponse = await _httpClient.PostAsJsonAsync("/api/embed", batchReq, cancellationToken);
                if (batchResponse.IsSuccessStatusCode)
                {
                    var batchResult = await batchResponse.Content.ReadFromJsonAsync<OllamaEmbedBatchResponse>(cancellationToken: cancellationToken);
                    var first = batchResult?.Embeddings?.FirstOrDefault();
                    if (first != null && first.Length > 0)
                    {
                        return first;
                    }
                }

                var errorMsg = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning($"Ollama embedding failed for model '{model}'. Status: {response.StatusCode}. Response: {errorMsg}", nameof(OllamaEmbeddingService));
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception generating embedding with model '{model}'", ex, nameof(OllamaEmbeddingService));
                return null;
            }
        }

        public async Task<List<float[]>?> GenerateEmbeddingsBatchAsync(List<string> texts, CancellationToken cancellationToken = default)
        {
            if (texts == null || texts.Count == 0)
            {
                return new List<float[]>();
            }

            var model = GetModelName();

            try
            {
                // Try batch endpoint /api/embed first
                var batchReq = new OllamaEmbedBatchRequest
                {
                    Model = model,
                    Input = texts
                };

                using var batchResponse = await _httpClient.PostAsJsonAsync("/api/embed", batchReq, cancellationToken);
                if (batchResponse.IsSuccessStatusCode)
                {
                    var batchResult = await batchResponse.Content.ReadFromJsonAsync<OllamaEmbedBatchResponse>(cancellationToken: cancellationToken);
                    if (batchResult?.Embeddings != null && batchResult.Embeddings.Count == texts.Count)
                    {
                        return batchResult.Embeddings;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Batch /api/embed encountered issue, falling back to individual embedding generation: {ex.Message}", nameof(OllamaEmbeddingService));
            }

            // Fallback: Generate one by one
            var results = new List<float[]>();
            foreach (var t in texts)
            {
                var emb = await GenerateEmbeddingAsync(t, cancellationToken);
                if (emb == null)
                {
                    _logger.LogWarning($"Failed to generate embedding for a text chunk in batch", nameof(OllamaEmbeddingService));
                    return null;
                }
                results.Add(emb);
            }

            return results;
        }
    }
}
