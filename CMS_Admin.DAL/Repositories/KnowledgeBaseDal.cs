using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using CMS_Admin.Models;

namespace CMS_Admin.DAL.Repositories
{
    public class KnowledgeBaseDal : IKnowledgeBaseDal
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public KnowledgeBaseDal(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<KnowledgeDocumentListItemDto> GetAllDocuments(string? searchText)
        {
            var list = new List<KnowledgeDocumentListItemDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_KnowledgeDocument_GetAll", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@SearchText", SqlDbType.NVarChar, 100)
            {
                Value = (object?)searchText ?? DBNull.Value
            });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new KnowledgeDocumentListItemDto
                {
                    Id = reader.GetGuid(reader.GetOrdinal("Id")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    FileName = reader.GetString(reader.GetOrdinal("FileName")),
                    FileType = reader.GetString(reader.GetOrdinal("FileType")),
                    FileSize = reader.GetInt64(reader.GetOrdinal("FileSize")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    ChunkCount = reader.GetInt32(reader.GetOrdinal("ChunkCount")),
                    CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("ModifiedBy")),
                    ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate"))
                });
            }

            return list;
        }

        public KnowledgeDocumentDetailDto? GetDocumentById(Guid id)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_KnowledgeDocument_GetById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });

            conn.Open();
            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                return null;
            }

            var doc = new KnowledgeDocumentDetailDto
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                FileName = reader.GetString(reader.GetOrdinal("FileName")),
                FileType = reader.GetString(reader.GetOrdinal("FileType")),
                FileSize = reader.GetInt64(reader.GetOrdinal("FileSize")),
                Content = reader.GetString(reader.GetOrdinal("Content")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                ChunkCount = reader.GetInt32(reader.GetOrdinal("ChunkCount")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                ModifiedBy = reader.IsDBNull(reader.GetOrdinal("ModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("ModifiedBy")),
                ModifiedDate = reader.IsDBNull(reader.GetOrdinal("ModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("ModifiedDate"))
            };

            // Read second result set (chunks)
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    doc.Chunks.Add(new KnowledgeDocumentChunkDto
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        DocumentId = reader.GetGuid(reader.GetOrdinal("DocumentId")),
                        ChunkIndex = reader.GetInt32(reader.GetOrdinal("ChunkIndex")),
                        Content = reader.GetString(reader.GetOrdinal("Content")),
                        CharacterCount = reader.GetInt32(reader.GetOrdinal("CharacterCount")),
                        CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                        HasEmbedding = reader.GetInt32(reader.GetOrdinal("HasEmbedding")) == 1,
                        EmbeddingModel = reader.IsDBNull(reader.GetOrdinal("EmbeddingModel")) ? null : reader.GetString(reader.GetOrdinal("EmbeddingModel")),
                        EmbeddedDate = reader.IsDBNull(reader.GetOrdinal("EmbeddedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("EmbeddedDate"))
                    });
                }
            }

            return doc;
        }

        public Guid InsertDocument(KnowledgeDocumentInsertDto document, List<KnowledgeDocumentChunkInsertDto> chunks)
        {
            using var conn = _connectionFactory.CreateConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                // 1. Insert Document
                using (var docCmd = new SqlCommand("dbo.use_KnowledgeDocument_Insert", conn, transaction))
                {
                    docCmd.CommandType = CommandType.StoredProcedure;
                    docCmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = document.Id });
                    docCmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = document.Title });
                    docCmd.Parameters.Add(new SqlParameter("@FileName", SqlDbType.NVarChar, 260) { Value = document.FileName });
                    docCmd.Parameters.Add(new SqlParameter("@FileType", SqlDbType.NVarChar, 50) { Value = document.FileType });
                    docCmd.Parameters.Add(new SqlParameter("@FileSize", SqlDbType.BigInt) { Value = document.FileSize });
                    docCmd.Parameters.Add(new SqlParameter("@Content", SqlDbType.NVarChar, -1) { Value = document.Content });
                    docCmd.Parameters.Add(new SqlParameter("@Status", SqlDbType.NVarChar, 50) { Value = document.Status });
                    docCmd.Parameters.Add(new SqlParameter("@ChunkCount", SqlDbType.Int) { Value = document.ChunkCount });
                    docCmd.Parameters.Add(new SqlParameter("@CreatedBy", SqlDbType.NVarChar, 100) { Value = document.CreatedBy });

                    docCmd.ExecuteNonQuery();
                }

                // 2. Insert Chunks
                foreach (var chunk in chunks)
                {
                    using var chunkCmd = new SqlCommand("dbo.use_KnowledgeDocumentChunk_Insert", conn, transaction);
                    chunkCmd.CommandType = CommandType.StoredProcedure;
                    chunkCmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = chunk.Id });
                    chunkCmd.Parameters.Add(new SqlParameter("@DocumentId", SqlDbType.UniqueIdentifier) { Value = chunk.DocumentId });
                    chunkCmd.Parameters.Add(new SqlParameter("@ChunkIndex", SqlDbType.Int) { Value = chunk.ChunkIndex });
                    chunkCmd.Parameters.Add(new SqlParameter("@Content", SqlDbType.NVarChar, -1) { Value = chunk.Content });
                    chunkCmd.Parameters.Add(new SqlParameter("@CharacterCount", SqlDbType.Int) { Value = chunk.CharacterCount });
                    chunkCmd.Parameters.Add(new SqlParameter("@Embedding", SqlDbType.NVarChar, -1) { Value = (object?)chunk.Embedding ?? DBNull.Value });
                    chunkCmd.Parameters.Add(new SqlParameter("@EmbeddingModel", SqlDbType.NVarChar, 100) { Value = (object?)chunk.EmbeddingModel ?? DBNull.Value });

                    chunkCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return document.Id;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public bool SoftDeleteDocument(Guid id, string modifiedBy)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_KnowledgeDocument_SoftDelete", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id });
            cmd.Parameters.Add(new SqlParameter("@ModifiedBy", SqlDbType.NVarChar, 100) { Value = modifiedBy });

            conn.Open();
            var rowsAffected = cmd.ExecuteScalar();
            return rowsAffected != null && Convert.ToInt32(rowsAffected) > 0;
        }

        public bool ExistsByFileName(string fileName)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.tblKnowledgeDocument WHERE FileName = @FileName AND IsDeleted = 0", conn);
            cmd.Parameters.Add(new SqlParameter("@FileName", SqlDbType.NVarChar, 260) { Value = fileName });

            conn.Open();
            var count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0;
        }

        public bool UpdateChunkEmbedding(Guid chunkId, string embeddingJson, string embeddingModel)
        {
            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_KnowledgeDocumentChunk_UpdateEmbedding", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = chunkId });
            cmd.Parameters.Add(new SqlParameter("@Embedding", SqlDbType.NVarChar, -1) { Value = embeddingJson });
            cmd.Parameters.Add(new SqlParameter("@EmbeddingModel", SqlDbType.NVarChar, 100) { Value = embeddingModel });

            conn.Open();
            var rowsAffected = cmd.ExecuteScalar();
            return rowsAffected != null && Convert.ToInt32(rowsAffected) > 0;
        }

        public List<KnowledgeDocumentChunkDto> GetPendingEmbeddingChunks(Guid? documentId = null)
        {
            var list = new List<KnowledgeDocumentChunkDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_KnowledgeDocumentChunk_GetPendingEmbeddings", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@DocumentId", SqlDbType.UniqueIdentifier)
            {
                Value = (object?)documentId ?? DBNull.Value
            });

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new KnowledgeDocumentChunkDto
                {
                    Id = reader.GetGuid(reader.GetOrdinal("Id")),
                    DocumentId = reader.GetGuid(reader.GetOrdinal("DocumentId")),
                    ChunkIndex = reader.GetInt32(reader.GetOrdinal("ChunkIndex")),
                    Content = reader.GetString(reader.GetOrdinal("Content")),
                    CharacterCount = reader.GetInt32(reader.GetOrdinal("CharacterCount")),
                    CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                    HasEmbedding = false
                });
            }

            return list;
        }

        public List<KnowledgeChunkVectorDto> GetAllActiveChunkVectors()
        {
            var list = new List<KnowledgeChunkVectorDto>();

            using var conn = _connectionFactory.CreateConnection();
            using var cmd = new SqlCommand("dbo.use_KnowledgeDocumentChunk_GetAllVectors", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new KnowledgeChunkVectorDto
                {
                    Id = reader.GetGuid(reader.GetOrdinal("Id")),
                    DocumentId = reader.GetGuid(reader.GetOrdinal("DocumentId")),
                    DocumentTitle = reader.GetString(reader.GetOrdinal("DocumentTitle")),
                    ChunkIndex = reader.GetInt32(reader.GetOrdinal("ChunkIndex")),
                    Content = reader.GetString(reader.GetOrdinal("Content")),
                    EmbeddingJson = reader.GetString(reader.GetOrdinal("EmbeddingJson"))
                });
            }

            return list;
        }
    }
}
