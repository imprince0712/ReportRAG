using ReportRAG.Domain.Enums;
using ReportRAG.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Entities
{
    public class Report
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public ReportType Type { get; set; }
        public ReportPriority Priority { get; set; }
        public ProcessingStatus Status { get; set; } = ProcessingStatus.Pending;
        public ReportMetadata Metadata { get; set; } = new ReportMetadata();
        public List<ReportChunk> Chunks { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    }
}
