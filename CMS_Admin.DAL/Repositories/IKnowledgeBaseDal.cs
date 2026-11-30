using System;
using System.Collections.Generic;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public interface IKnowledgeBaseDal
    {
        List<KnowledgeDocumentListItemDto> GetAllDocuments(string? searchText);
        KnowledgeDocumentDetailDto? GetDocumentById(Guid id);
        Guid InsertDocument(KnowledgeDocumentInsertDto document, List<KnowledgeDocumentChunkInsertDto> chunks);
        bool SoftDeleteDocument(Guid id, string modifiedBy);
        bool ExistsByFileName(string fileName);
        bool UpdateChunkEmbedding(Guid chunkId, string embeddingJson, string embeddingModel);
        List<KnowledgeDocumentChunkDto> GetPendingEmbeddingChunks(Guid? documentId = null);
        List<KnowledgeChunkVectorDto> GetAllActiveChunkVectors();
    }
}
