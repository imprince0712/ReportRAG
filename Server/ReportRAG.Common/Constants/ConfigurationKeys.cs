using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Constants
{
    public static class ConfigurationKeys
    {
        public const string OpenAIApiKey = "OpenAISettings:ApiKey";
        public const string OpenAIModel = "OpenAISettings:ChatModel";
        public const string EmbeddingModel = "OpenAISettings:EmbeddingModel";
        public const string ReportsDirectory = "RAGSettings:ReportsDirectory";
        public const string IndexDirectory = "RAGSettings:IndexDirectory";
        public const string ChunkSize = "RAGSettings:ChunkSize";
        public const string ChunkOverlap = "RAGSettings:ChunkOverlap";
    }
}
