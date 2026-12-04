namespace NewsFlow.Models
{
    public class SearchHistory
    {
        public int Id { get; set; }

        public string Query { get; set; } = string.Empty;

        public int SearchCount { get; set; }

        public DateTime LastSearchedAt { get; set; }
    }
}
