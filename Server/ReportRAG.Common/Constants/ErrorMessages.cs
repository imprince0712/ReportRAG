using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Constants
{
    public static class ErrorMessages
    {
        public const string ReportNotFound = "Report not found with the specified ID";
        public const string IndexingFailed = "Failed to index the report";
        public const string InvalidFileFormat = "Unsupported file format";
        public const string FileNotFound = "File not found at the specified path";
        public const string InvalidApiKey = "Invalid or missing API key";
        public const string SearchFailed = "Failed to perform search operation";
        public const string ValidationFailed = "Validation failed";
        public const string UnexpectedError = "An unexpected error occurred";
    }
}
