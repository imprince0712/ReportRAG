using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Application.DTOs
{
    public class StatisticsOverviewDto
    {
        public int TotalReports { get; set; }
        public Dictionary<string, int> ReportsByType { get; set; } = new();
        public Dictionary<string, int> ReportsByDepartment { get; set; } = new();
        public Dictionary<string, int> ReportsByStatus { get; set; } = new();
        public List<ReportDto> RecentReports { get; set; } = new();
    }
}
