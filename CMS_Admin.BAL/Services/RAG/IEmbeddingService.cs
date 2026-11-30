using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CMS_Admin.BAL.Services.RAG
{
    public interface IEmbeddingService
    {
        /// <summary>
        /// Generates a vector embedding for a single text chunk.
        /// </summary>
        Task<float[]?> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default);

        /// <summary>
        /// Generates vector embeddings for a list of text chunks.
        /// </summary>
        Task<List<float[]>?> GenerateEmbeddingsBatchAsync(List<string> texts, CancellationToken cancellationToken = default);

        /// <summary>
        /// Returns the name of the active embedding model (e.g. nomic-embed-text).
        /// </summary>
        string GetModelName();
    }
}
