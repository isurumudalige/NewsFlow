namespace NewsFlow.Models.DTOs
{
    public class ArticleSummaryDto
    {
        public string Summary { get; set; } = string.Empty;

        public List<string> Bullets { get; set; } = new();
    }
}
