namespace NewsFlow.Models.ViewModels
{
    public class SubscriptionStatisticsVM
    {
        public int TotalUsers { get; set; }
        public int TotalSubscriptions { get; set; }
        public int NewsletterSubscribers { get; set; }
        public int PremiumSubscribers { get; set; }
        public int BasicSubscribers { get; set; }
    }
}
