using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Application.DTOs
{
    public class BatchIndexResultDto
    {
        public int TotalFiles { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<string> FailedFiles { get; set; } = new();
        public Dictionary<string, string> Errors { get; set; } = new();
        public double TotalTimeSeconds { get; set; }
    }
}
