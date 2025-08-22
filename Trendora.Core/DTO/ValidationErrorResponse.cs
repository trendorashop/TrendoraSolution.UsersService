using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trendora.Core.DTO
{
    public class ValidationErrorResponse
    {
        // Dictionary to map field => list of error messages
        public Dictionary<string, List<string>> Errors { get; set; } = new();
    }
}
