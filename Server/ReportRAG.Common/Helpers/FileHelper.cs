using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Helpers
{
    public static class FileHelper
    {
        private static readonly string[] SupportedExtensions = { ".txt", ".pdf", ".docx", ".md" };

        public static bool IsSupportedFileType(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            return SupportedExtensions.Contains(extension);
        }

        public static long GetFileSizeInBytes(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            return new FileInfo(filePath).Length;
        }

        public static string GetFileExtension(string filePath)
        {
            return Path.GetExtension(filePath).ToLowerInvariant();
        }

        public static string SanitizeFileName(string fileName)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            return string.Join("_", fileName.Split(invalidChars));
        }
    }
}
