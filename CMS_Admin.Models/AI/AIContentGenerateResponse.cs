using System.Collections.Generic;

namespace CMS_Admin.Models.AI
{
    public class AIContentGenerateResponse
    {
        public string Module { get; set; } = string.Empty;

        public string Action { get; set; } = "Generate";

        public bool Success { get; set; } = true;

        public Dictionary<string, object> Data { get; set; } = new();

        public string? Message { get; set; }
    }
}
