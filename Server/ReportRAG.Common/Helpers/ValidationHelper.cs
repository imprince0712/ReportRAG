using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsValidId(string? id)
        {
            return !string.IsNullOrWhiteSpace(id) && Guid.TryParse(id, out _);
        }

        public static bool IsValidFilePath(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return false;

            try
            {
                return Path.IsPathFullyQualified(filePath);
            }
            catch
            {
                return false;
            }
        }

        public static bool IsValidUrl(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}
