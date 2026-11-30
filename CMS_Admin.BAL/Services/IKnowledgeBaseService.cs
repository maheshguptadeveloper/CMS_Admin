using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using CMS_Admin.Models;

namespace CMS_Admin.BAL.Services
{
    public interface IKnowledgeBaseService
    {
        List<KnowledgeDocumentListItemDto> GetAllDocuments(string? searchText);
        KnowledgeDocumentDetailDto? GetDocumentById(Guid id);
        Task<(bool Success, string Message, KnowledgeDocumentResponse? Document)> IngestDocumentAsync(IFormFile file, string title, string createdBy);
        (bool Success, string Message) DeleteDocument(Guid id, string modifiedBy);
        Task<GenerateEmbeddingsResultDto> GeneratePendingEmbeddingsAsync(Guid? documentId = null);
        Task<List<KnowledgeSearchResultDto>> SearchSimilarChunksAsync(string query, int topK = 3, double minSimilarity = 0.50);
    }
}
