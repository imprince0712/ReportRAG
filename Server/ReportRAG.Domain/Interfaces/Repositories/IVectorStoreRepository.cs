using ReportRAG.Domain.Entities;
using ReportRAG.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Interfaces.Repositories
{
    public interface IVectorStoreRepository
    {
        Task StoreChunkAsync(ReportChunk chunk, CancellationToken cancellationToken = default);
        Task StoreChunksAsync(List<ReportChunk> chunks, CancellationToken cancellationToken = default);
        Task<List<SearchResult>> SearchAsync(EmbeddingVector queryEmbedding, int topK,
            CancellationToken cancellationToken = default);
        Task<ReportChunk?> GetChunkByIdAsync(string chunkId, CancellationToken cancellationToken = default);
        Task<List<ReportChunk>> GetChunksByReportIdAsync(string reportId, CancellationToken cancellationToken = default);
        Task DeleteChunksByReportIdAsync(string reportId, CancellationToken cancellationToken = default);
        Task<int> GetTotalChunksCountAsync(CancellationToken cancellationToken = default);
    }
}
