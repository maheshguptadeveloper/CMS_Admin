using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CMS_Admin.Models
{
    public class AINewsGenerateRequest
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(300, ErrorMessage = "Title cannot exceed 300 characters.")]
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string? Category { get; set; }

        [JsonPropertyName("shortDescription")]
        public string? ShortDescription { get; set; }

        [JsonPropertyName("language")]
        public string Language { get; set; } = "English";

        [JsonPropertyName("tone")]
        public string Tone { get; set; } = "Professional";
    }
}
