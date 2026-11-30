using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CMS_Admin.Models
{
    public class RagSettings
    {
        public int ChunkSize { get; set; } = 1000;
        public int ChunkOverlap { get; set; } = 200;
        public long MaxFileSizeBytes { get; set; } = 10485760; // 10 MB
        public string[] AllowedExtensions { get; set; } = new[] { ".txt", ".pdf", ".docx" };
        public string EmbeddingModel { get; set; } = "nomic-embed-text";
        public string OllamaBaseUrl { get; set; } = "http://localhost:11434";
    }

    public class KnowledgeDocumentListItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string Status { get; set; } = "Processed";
        public int ChunkCount { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class KnowledgeDocumentChunkDto
    {
        public Guid Id { get; set; }
        public Guid DocumentId { get; set; }
        public int ChunkIndex { get; set; }
        public string Content { get; set; } = string.Empty;
        public int CharacterCount { get; set; }
        public bool HasEmbedding { get; set; }
        public string? EmbeddingModel { get; set; }
        public DateTime? EmbeddedDate { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class KnowledgeDocumentDetailDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = "Processed";
        public int ChunkCount { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public List<KnowledgeDocumentChunkDto> Chunks { get; set; } = new();
    }

    public class KnowledgeDocumentInsertDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = "Processed";
        public int ChunkCount { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class KnowledgeDocumentChunkInsertDto
    {
        public Guid Id { get; set; }
        public Guid DocumentId { get; set; }
        public int ChunkIndex { get; set; }
        public string Content { get; set; } = string.Empty;
        public int CharacterCount { get; set; }
        public string? Embedding { get; set; }
        public string? EmbeddingModel { get; set; }
    }

    public class UploadKnowledgeDocumentRequest
    {
        public string Title { get; set; } = string.Empty;
    }

    public class KnowledgeDocumentResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string Status { get; set; } = string.Empty;
        public int ChunkCount { get; set; }
        public string? ContentPreview { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public List<KnowledgeDocumentChunkDto> Chunks { get; set; } = new();
    }

    public class GenerateEmbeddingsResultDto
    {
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public string ModelUsed { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class KnowledgeChunkVectorDto
    {
        public Guid Id { get; set; }
        public Guid DocumentId { get; set; }
        public string DocumentTitle { get; set; } = string.Empty;
        public int ChunkIndex { get; set; }
        public string Content { get; set; } = string.Empty;
        public string EmbeddingJson { get; set; } = string.Empty;
    }

    public class KnowledgeSearchResultDto
    {
        public Guid ChunkId { get; set; }
        public Guid DocumentId { get; set; }
        public string DocumentTitle { get; set; } = string.Empty;
        public int ChunkIndex { get; set; }
        public string Content { get; set; } = string.Empty;
        public double SimilarityScore { get; set; }
    }
}
