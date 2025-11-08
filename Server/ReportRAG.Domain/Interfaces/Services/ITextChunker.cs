using ReportRAG.Domain.Entities;
using ReportRAG.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Interfaces.Services
{
    public interface ITextChunker
    {
        List<ReportChunk> ChunkText(string text, string reportId, ReportMetadata metadata);
    }
}
