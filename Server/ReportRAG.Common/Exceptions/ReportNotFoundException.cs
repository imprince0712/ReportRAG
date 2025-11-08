using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Exceptions
{
    public class ReportNotFoundException : Exception
    {
        public string ReportId { get;} 
        public ReportNotFoundException(string reportId) 
            : base($"Report with ID '{reportId}' was not found.")
        {
            ReportId = reportId;
        }

        public ReportNotFoundException(string reportId, string message)
            : base(message)
        {
            ReportId = reportId;
        }
    }
}
