using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using CMS_Admin.BAL.Helpers;
using CMS_Admin.BAL.Services.RAG;
using CMS_Admin.DAL.Repositories;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public class KnowledgeBaseService : IKnowledgeBaseService
    {
        private readonly IKnowledgeBaseDal _dal;
        private readonly IDocumentTextExtractorFactory _extractorFactory;
        private readonly IDocumentChunker _chunker;
        private readonly IEmbeddingService _embeddingService;
        private readonly RagSettings _settings;
        private readonly IFileLoggerService _logger;

        public KnowledgeBaseService(
            IKnowledgeBaseDal dal,
            IDocumentTextExtractorFactory extractorFactory,
            IDocumentChunker chunker,
            IEmbeddingService embeddingService,
            IOptions<RagSettings> ragOptions,
            IFileLoggerService logger)
        {
            _dal = dal ?? throw new ArgumentNullException(nameof(dal));
            _extractorFactory = extractorFactory ?? throw new ArgumentNullException(nameof(extractorFactory));
            _chunker = chunker ?? throw new ArgumentNullException(nameof(chunker));
            _embeddingService = embeddingService ?? throw new ArgumentNullException(nameof(embeddingService));
            _settings = ragOptions?.Value ?? new RagSettings();
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public List<KnowledgeDocumentListItemDto> GetAllDocuments(string? searchText)
        {
            try
            {
                return _dal.GetAllDocuments(searchText);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error retrieving knowledge documents list", ex, nameof(KnowledgeBaseService));
                throw;
            }
        }

        public KnowledgeDocumentDetailDto? GetDocumentById(Guid id)
        {
            try
            {
                return _dal.GetDocumentById(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error retrieving knowledge document with ID: {id}", ex, nameof(KnowledgeBaseService));
                throw;
            }
        }

        public async Task<(bool Success, string Message, KnowledgeDocumentResponse? Document)> IngestDocumentAsync(
            IFormFile file, string title, string createdBy)
        {
            _logger.LogInformation($"Document ingestion started for file: '{file?.FileName}', title: '{title}' by User '{createdBy}'", nameof(KnowledgeBaseService));

            // 1. Validation: file existence & length
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("Ingestion rejected: uploaded file is empty or null.", nameof(KnowledgeBaseService));
                return (false, "Please select a valid, non-empty document file to upload.", null);
            }

            // 2. Validation: title
            var sanitizedTitle = title?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(sanitizedTitle))
            {
                sanitizedTitle = Path.GetFileNameWithoutExtension(file.FileName);
            }

            if (sanitizedTitle.Length > 250)
            {
                sanitizedTitle = sanitizedTitle.Substring(0, 250);
            }

            // 3. Validation: file extension
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !_extractorFactory.IsSupported(ext))
            {
                _logger.LogWarning($"Ingestion rejected: unsupported file extension '{ext}' for file '{file.FileName}'", nameof(KnowledgeBaseService));
                return (false, $"Unsupported file type '{ext}'. Only .txt, .pdf, and .docx documents are currently supported.", null);
            }

            // 4. Validation: file size
            var maxAllowedBytes = _settings.MaxFileSizeBytes > 0 ? _settings.MaxFileSizeBytes : 10 * 1024 * 1024;
            if (file.Length > maxAllowedBytes)
            {
                var maxMb = maxAllowedBytes / (1024 * 1024);
                _logger.LogWarning($"Ingestion rejected: file size ({file.Length} bytes) exceeds limit ({maxAllowedBytes} bytes)", nameof(KnowledgeBaseService));
                return (false, $"The uploaded file exceeds the maximum allowed size of {maxMb} MB.", null);
            }

            // 5. Validation: duplicate file check
            if (_dal.ExistsByFileName(file.FileName))
            {
                _logger.LogWarning($"Ingestion warning: file with name '{file.FileName}' already exists in active knowledge base.", nameof(KnowledgeBaseService));
                return (false, $"A document with the file name '{file.FileName}' already exists in the Knowledge Base. Please rename or delete the existing document first.", null);
            }

            // 6. Extract text
            string extractedText;
            try
            {
                var extractor = _extractorFactory.GetExtractor(ext);
                using var stream = file.OpenReadStream();
                extractedText = await extractor.ExtractTextAsync(stream, file.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to extract text from file '{file.FileName}'", ex, nameof(KnowledgeBaseService));
                return (false, $"Failed to read and extract text from the document: {ex.Message}", null);
            }

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                _logger.LogWarning($"Ingestion rejected: extracted text is empty for file '{file.FileName}'", nameof(KnowledgeBaseService));
                return (false, "The uploaded document contains no extractable text content. (Scanned images without OCR are not supported in plain text extraction).", null);
            }

            _logger.LogInformation($"Text extracted successfully from '{file.FileName}': {extractedText.Length} characters.", nameof(KnowledgeBaseService));

            // 7. Chunk text
            var chunkSize = _settings.ChunkSize > 0 ? _settings.ChunkSize : 1000;
            var chunkOverlap = _settings.ChunkOverlap >= 0 ? _settings.ChunkOverlap : 200;

            List<string> rawChunks;
            try
            {
                rawChunks = _chunker.ChunkText(extractedText, chunkSize, chunkOverlap);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error chunking document text for '{file.FileName}'", ex, nameof(KnowledgeBaseService));
                return (false, $"Error occurred while splitting document into chunks: {ex.Message}", null);
            }

            if (rawChunks == null || rawChunks.Count == 0)
            {
                _logger.LogWarning($"Ingestion rejected: 0 chunks created for '{file.FileName}'", nameof(KnowledgeBaseService));
                return (false, "Failed to create document chunks from the extracted text.", null);
            }

            _logger.LogInformation($"Generated {rawChunks.Count} chunks for document '{file.FileName}' (chunkSize={chunkSize}, overlap={chunkOverlap}).", nameof(KnowledgeBaseService));

            // 8. Prepare entity models & save to database
            var documentId = Guid.NewGuid();
            var docInsert = new KnowledgeDocumentInsertDto
            {
                Id = documentId,
                Title = sanitizedTitle,
                FileName = file.FileName,
                FileType = ext,
                FileSize = file.Length,
                Content = extractedText,
                Status = "Processed",
                ChunkCount = rawChunks.Count,
                CreatedBy = string.IsNullOrWhiteSpace(createdBy) ? "ADMIN" : createdBy
            };

            // 8. Generate embeddings for chunks
            var modelName = _embeddingService.GetModelName();
            _logger.LogInformation($"Generating embeddings for {rawChunks.Count} chunks using model '{modelName}'", nameof(KnowledgeBaseService));

            var chunkInserts = new List<KnowledgeDocumentChunkInsertDto>();
            for (int i = 0; i < rawChunks.Count; i++)
            {
                var chunkContent = rawChunks[i];
                string? embeddingJson = null;

                try
                {
                    var vector = await _embeddingService.GenerateEmbeddingAsync(chunkContent);
                    if (vector != null && vector.Length > 0)
                    {
                        embeddingJson = System.Text.Json.JsonSerializer.Serialize(vector);
                    }
                }
                catch (Exception embEx)
                {
                    _logger.LogWarning($"Could not generate embedding for chunk {i + 1} of document '{file.FileName}': {embEx.Message}", nameof(KnowledgeBaseService));
                }

                chunkInserts.Add(new KnowledgeDocumentChunkInsertDto
                {
                    Id = Guid.NewGuid(),
                    DocumentId = documentId,
                    ChunkIndex = i + 1,
                    Content = chunkContent,
                    CharacterCount = chunkContent.Length,
                    Embedding = embeddingJson,
                    EmbeddingModel = embeddingJson != null ? modelName : null
                });
            }

            try
            {
                _dal.InsertDocument(docInsert, chunkInserts);
                _logger.LogInformation($"Document '{file.FileName}' (ID: {documentId}) and {chunkInserts.Count} chunks saved to SQL Server successfully.", nameof(KnowledgeBaseService));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Database error saving document '{file.FileName}'", ex, nameof(KnowledgeBaseService));
                return (false, $"Failed to save document and chunks to the database: {ex.Message}", null);
            }

            // 9. Build response
            var response = new KnowledgeDocumentResponse
            {
                Id = documentId,
                Title = docInsert.Title,
                FileName = docInsert.FileName,
                FileType = docInsert.FileType,
                FileSize = docInsert.FileSize,
                Status = docInsert.Status,
                ChunkCount = docInsert.ChunkCount,
                ContentPreview = extractedText.Length > 200 ? extractedText.Substring(0, 200) + "..." : extractedText,
                CreatedBy = docInsert.CreatedBy,
                CreatedDate = DateTime.UtcNow,
                Chunks = chunkInserts.Select(c => new KnowledgeDocumentChunkDto
                {
                    Id = c.Id,
                    DocumentId = c.DocumentId,
                    ChunkIndex = c.ChunkIndex,
                    Content = c.Content,
                    CharacterCount = c.CharacterCount,
                    HasEmbedding = !string.IsNullOrEmpty(c.Embedding),
                    EmbeddingModel = c.EmbeddingModel,
                    EmbeddedDate = !string.IsNullOrEmpty(c.Embedding) ? DateTime.UtcNow : null,
                    CreatedDate = DateTime.UtcNow
                }).ToList()
            };

            var embeddedCount = chunkInserts.Count(c => !string.IsNullOrEmpty(c.Embedding));
            return (true, $"Document '{file.FileName}' processed into {rawChunks.Count} chunks ({embeddedCount}/{rawChunks.Count} embedded).", response);
        }

        public (bool Success, string Message) DeleteDocument(Guid id, string modifiedBy)
        {
            _logger.LogInformation($"Soft delete requested for Knowledge Document ID: {id} by User '{modifiedBy}'", nameof(KnowledgeBaseService));

            try
            {
                var deleted = _dal.SoftDeleteDocument(id, string.IsNullOrWhiteSpace(modifiedBy) ? "ADMIN" : modifiedBy);
                if (!deleted)
                {
                    _logger.LogWarning($"Document not found or already deleted: ID {id}", nameof(KnowledgeBaseService));
                    return (false, "Document not found or has already been deleted.");
                }

                _logger.LogInformation($"Knowledge Document ID: {id} successfully soft deleted.", nameof(KnowledgeBaseService));
                return (true, "Document successfully deleted from the Knowledge Base.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting Knowledge Document ID: {id}", ex, nameof(KnowledgeBaseService));
                return (false, $"An error occurred while deleting the document: {ex.Message}");
            }
        }

        public async Task<GenerateEmbeddingsResultDto> GeneratePendingEmbeddingsAsync(Guid? documentId = null)
        {
            var modelName = _embeddingService.GetModelName();
            _logger.LogInformation($"Starting batch embedding generation for pending chunks (documentId: {documentId}, model: {modelName})", nameof(KnowledgeBaseService));

            var pendingChunks = _dal.GetPendingEmbeddingChunks(documentId);
            var result = new GenerateEmbeddingsResultDto
            {
                TotalProcessed = pendingChunks.Count,
                ModelUsed = modelName
            };

            if (pendingChunks.Count == 0)
            {
                result.Message = "All chunks already have vector embeddings.";
                return result;
            }

            foreach (var chunk in pendingChunks)
            {
                try
                {
                    var vector = await _embeddingService.GenerateEmbeddingAsync(chunk.Content);
                    if (vector != null && vector.Length > 0)
                    {
                        var json = System.Text.Json.JsonSerializer.Serialize(vector);
                        var updated = _dal.UpdateChunkEmbedding(chunk.Id, json, modelName);
                        if (updated)
                        {
                            result.SuccessCount++;
                        }
                        else
                        {
                            result.FailureCount++;
                        }
                    }
                    else
                    {
                        result.FailureCount++;
                        _logger.LogWarning($"Embedding generation returned null for chunk ID: {chunk.Id}", nameof(KnowledgeBaseService));
                    }
                }
                catch (Exception ex)
                {
                    result.FailureCount++;
                    _logger.LogError($"Failed to generate or save embedding for chunk ID: {chunk.Id}", ex, nameof(KnowledgeBaseService));
                }
            }

            result.Message = $"Processed {result.TotalProcessed} chunks: {result.SuccessCount} embedded successfully, {result.FailureCount} failed.";
            _logger.LogInformation(result.Message, nameof(KnowledgeBaseService));
            return result;
        }

        public async Task<List<KnowledgeSearchResultDto>> SearchSimilarChunksAsync(string query, int topK = 3, double minSimilarity = 0.50)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<KnowledgeSearchResultDto>();
            }

            try
            {
                // 1. Generate vector embedding for user query
                var queryVector = await _embeddingService.GenerateEmbeddingAsync(query);
                if (queryVector == null || queryVector.Length == 0)
                {
                    _logger.LogWarning($"Could not generate embedding for query: '{query}'", nameof(KnowledgeBaseService));
                    return new List<KnowledgeSearchResultDto>();
                }

                // 2. Fetch all active chunk vectors from SQL Server
                var chunkVectors = _dal.GetAllActiveChunkVectors();
                if (chunkVectors == null || chunkVectors.Count == 0)
                {
                    return new List<KnowledgeSearchResultDto>();
                }

                var scoredList = new List<KnowledgeSearchResultDto>();

                // 3. Compute cosine similarity for each chunk
                foreach (var chunk in chunkVectors)
                {
                    if (string.IsNullOrWhiteSpace(chunk.EmbeddingJson)) continue;

                    try
                    {
                        var chunkVector = System.Text.Json.JsonSerializer.Deserialize<float[]>(chunk.EmbeddingJson);
                        if (chunkVector == null || chunkVector.Length != queryVector.Length) continue;

                        var similarity = ComputeCosineSimilarity(queryVector, chunkVector);
                        if (similarity >= minSimilarity)
                        {
                            scoredList.Add(new KnowledgeSearchResultDto
                            {
                                ChunkId = chunk.Id,
                                DocumentId = chunk.DocumentId,
                                DocumentTitle = chunk.DocumentTitle,
                                ChunkIndex = chunk.ChunkIndex,
                                Content = chunk.Content,
                                SimilarityScore = Math.Round(similarity, 4)
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Error deserializing embedding for chunk {chunk.Id}: {ex.Message}", nameof(KnowledgeBaseService));
                    }
                }

                // 4. Return top K ordered by similarity descending
                var topResults = scoredList
                    .OrderByDescending(s => s.SimilarityScore)
                    .Take(topK > 0 ? topK : 3)
                    .ToList();

                _logger.LogInformation($"RAG Similarity Search for query '{query}': evaluated {chunkVectors.Count} chunks, found {topResults.Count} matches >= {minSimilarity}", nameof(KnowledgeBaseService));
                return topResults;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception during SearchSimilarChunksAsync for query '{query}'", ex, nameof(KnowledgeBaseService));
                return new List<KnowledgeSearchResultDto>();
            }
        }

        private static double ComputeCosineSimilarity(float[] vectorA, float[] vectorB)
        {
            double dotProduct = 0.0;
            double normA = 0.0;
            double normB = 0.0;

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                normA += vectorA[i] * vectorA[i];
                normB += vectorB[i] * vectorB[i];
            }

            if (normA <= 0.0 || normB <= 0.0) return 0.0;
            return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }
    }
}
