using System.Text.Json.Serialization;

namespace CMS_Admin.Models
{
    public class AINewsGenerateResponse
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("shortDescription")]
        public string ShortDescription { get; set; } = string.Empty;

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("seoTitle")]
        public string SeoTitle { get; set; } = string.Empty;

        [JsonPropertyName("seoDescription")]
        public string SeoDescription { get; set; } = string.Empty;
    }
}
