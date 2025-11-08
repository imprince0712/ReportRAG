using ReportRAG.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Interfaces.Services
{
    public interface IEmbeddingService
    {
        Task<EmbeddingVector> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default);
        Task<List<EmbeddingVector>> GenerateEmbeddingsAsync(List<string> texts, CancellationToken cancellationToken = default);
    }
}
