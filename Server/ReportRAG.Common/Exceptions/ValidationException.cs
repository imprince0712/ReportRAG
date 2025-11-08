using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReportRAG.Common.Exceptions
{
    public class ValidationException : Exception
    {
        public Dictionary<string, string[]> Errors { get; }
        public ValidationException(Dictionary<string, string[]> errors)
            : base("One or more validations errors occured")
        {
            Errors = errors;
        }
         public ValidationException(string propertyName, string errorMessage)
            : base("Validation Error occured")
        {
            Errors = new Dictionary<string, string[]>
            {
                {propertyName, new string[]{errorMessage } }
            };
        }
    }
}
