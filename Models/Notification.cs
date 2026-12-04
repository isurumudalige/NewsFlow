namespace NewsFlow.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public string Message { get; set; }

        public bool IsRead { get; set; }
        public bool IsResolved { get; set; }
        public int? ArticleId { get; set; }

        public DateTime CreatedAt { get; set; }
        public string Type { get; set; } = "";
    }
}
