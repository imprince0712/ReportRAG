using ReportRAG.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Interfaces.Services
{
    public interface IDocumentLoader
    {
        Task<string> LoadDocumentAsync(string filePath, CancellationToken cancellationToken = default);
        Task<ReportMetadata> ExtractMetadataAsync(string filePath, CancellationToken cancellationToken = default);
        bool CanHandle(string fileExtension);
    }
}
