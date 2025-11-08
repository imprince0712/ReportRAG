using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Application.DTOs
{
    public class ReportDto
    {
        public string Id { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public ReportMetadataDto Metadata { get; set; } = new();
        public int ChunkCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ReportMetadataDto
    {
        public string Author { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime LastModifiedDate { get; set; }
        public long FileSizeBytes { get; set; }
        public string FileExtension { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public string Summary { get; set; } = string.Empty;
    }
}
