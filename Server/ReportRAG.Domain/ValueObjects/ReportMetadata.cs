using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Domain.ValueObjects
{
    public class ReportMetadata
    {
        public string Author { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;  
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime LastModifiedDate { get; set; } = DateTime.UtcNow;
        public long FileSizeBytes { get; set; } = 0;
        public string FileExtension { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new();
        public string Summary { get; set; } = string.Empty;
        public Dictionary<string, string> CustomProperties { get; set; } = new();

    }
}
