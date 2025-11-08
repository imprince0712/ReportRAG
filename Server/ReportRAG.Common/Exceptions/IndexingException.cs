using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Exceptions
{
    public class IndexingException : Exception
    {
        public string? FilePath { get; }

        public IndexingException(string message)
            : base(message)
        {
        }

        public IndexingException(string message, string filePath)
            : base(message)
        {
            FilePath = filePath;
        }

        public IndexingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public IndexingException(string message, string filePath, Exception innerException)
            : base(message, innerException)
        {
            FilePath = filePath;
        }
    }
}
