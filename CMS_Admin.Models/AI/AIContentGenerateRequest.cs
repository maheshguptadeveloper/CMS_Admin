using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CMS_Admin.Models.AI
{
    public class AIContentGenerateRequest
    {
        [Required(ErrorMessage = "Module is required (e.g. News, Events, Pages, Products, Directory, Banners).")]
        public string Module { get; set; } = string.Empty;

        public string Action { get; set; } = "Generate";

        public string Language { get; set; } = "English";

        public string Tone { get; set; } = "Professional";

        [Required(ErrorMessage = "Fields dictionary is required with at least one field provided.")]
        public Dictionary<string, string> Fields { get; set; } = new();

        public string? Instructions { get; set; }
    }
}
