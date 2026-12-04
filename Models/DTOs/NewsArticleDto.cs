namespace NewsFlow.Models.DTOs
{
    public class NewsArticleDto
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;

        public DateTime? PublishedAt { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
    }
}
