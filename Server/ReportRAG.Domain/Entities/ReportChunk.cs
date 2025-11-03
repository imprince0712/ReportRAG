using ReportRAG.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.Entities
{
    public class ReportChunk
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ReportId { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int ChunkIndex { get; set; }
        public int StartPosition { get; set; }
        public int EndPosition { get; set; }
        public EmbeddingVector? Embedding { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
