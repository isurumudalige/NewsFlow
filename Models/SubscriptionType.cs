namespace NewsFlow.Models
{
    public class SubscriptionType
    {
        public int Id { get; set; }

        public string TypeName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool HasPremiumAccess { get; set; }

        public bool HasNewsletter { get; set; }

        public bool HasArchiveAccess { get; set; }

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
