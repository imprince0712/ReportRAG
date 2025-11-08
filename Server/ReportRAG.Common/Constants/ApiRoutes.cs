using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Constants
{
    public static class ApiRoutes
    {
        public const string BaseApi = "api";
        public const string Version = "v1";

        public static class Reports
        {
            public const string Base = $"{BaseApi}/{Version}/reports";
            public const string GetAll = Base;
            public const string GetById = $"{Base}/{{id}}";
            public const string Upload = $"{Base}/upload";
            public const string Delete = $"{Base}/{{id}}";
        }

        public static class Indexing
        {
            public const string Base = $"{BaseApi}/{Version}/indexing";
            public const string Index = $"{Base}/index";
            public const string Batch = $"{Base}/batch";
            public const string ReindexAll = $"{Base}/reindex-all";
            public const string RetryFailed = $"{Base}/retry-failed";
        }

        public static class Search
        {
            public const string Base = $"{BaseApi}/{Version}/search";
            public const string Query = $"{Base}/query";
            public const string ByType = $"{Base}/by-type";
            public const string Similar = $"{Base}/similar/{{id}}";
        }

        public static class Statistics
        {
            public const string Base = $"{BaseApi}/{Version}/statistics";
            public const string Overview = $"{Base}/overview";
            public const string ByType = $"{Base}/by-type";
            public const string ByDepartment = $"{Base}/by-department";
        }

        public static class Health
        {
            public const string Base = $"{BaseApi}/{Version}/health";
            public const string Live = $"{Base}/live";
            public const string Ready = $"{Base}/ready";
            public const string Detailed = $"{Base}/detailed";
        }
    }
}
