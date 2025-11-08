using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Application.DTOs
{
    public class HealthReportDto
    {
        public string Status { get; set; } = "Healthy";
        public int TotalReports { get; set; }
        public int IndexedReports { get; set; }
        public int FailedReports { get; set; }
        public int PendingReports { get; set; }
        public long TotalChunks { get; set; }
        public Dictionary<string, int> TypeDistribution { get; set; } = new();
        public DateTime LastIndexTime { get; set; }
        public Dictionary<string, string> SystemInfo { get; set; } = new();
    }
}
