namespace NewsFlow.Models
{
    public class Article
    {
        public int Id { get; set; }

        public DateTime DateStamp { get; set; } = DateTime.UtcNow;

        public string Slug { get; set; } = string.Empty;

        public string Headline  { get; set; } = string.Empty;

        public string ContentSummary { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public int Views { get; set; }

        public int Likes { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public bool IsArchived { get; set; }

        public Category? Category { get; set; }

        public string Status { get; set; } = "Draft";        // Draft, PendingReview, Published, Rejected

        public bool IsEditorsChoice { get; set; } = false;

        public string WriterId { get; set; } = string.Empty;
        public string? EditorId { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? RejectedReason { get; set; }

        public bool IsPremium { get; set; } = false;
        public List<Comment> Comments { get; set; } = new();

    }
}
