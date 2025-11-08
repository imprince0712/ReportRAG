using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Application.DTOs
{
    public class QueryResponseDto
    {
        public string Query { get; set; } = string.Empty;
        public string GeneratedAnswer { get; set; } = string.Empty;
        public List<SearchResultDto> Results { get; set; } = new();
        public int TotalResultsFound { get; set; }
        public double ProcessingTimeSeconds { get; set; }
    }

    public class SearchResultDto
    {
        public string ReportId { get; set; } = string.Empty;
        public string ChunkId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public double RelevanceScore { get; set; }
        public int ChunkIndex { get; set; }
        public ReportMetadataDto? Metadata { get; set; }
    }
}
