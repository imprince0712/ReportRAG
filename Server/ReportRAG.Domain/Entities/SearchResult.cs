using ReportRAG.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Entities
{
    public class SearchResult
    {
        public string ReportId { get; set; } = string.Empty;
        public string ChunkId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public double RelevanceScore { get; set; }
        public int ChunkIndex { get; set; }
        public ReportMetadata? Metadata { get; set; }

    }
}
