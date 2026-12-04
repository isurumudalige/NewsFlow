using NewsFlow.Data;

namespace NewsFlow.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        public int SubscriptionTypeId { get; set; }

        public decimal Price { get; set; }

        public DateTime Created { get; set; } = DateTime.UtcNow;

        public DateTime Expires { get; set; } 

        public string UserId { get; set; } = string.Empty;

        public bool PaymentComplete { get; set; }

        public ApplicationUser User { get; set; }

        public SubscriptionType? SubscriptionType { get; set; }

        public bool IsActive => PaymentComplete && Expires > DateTime.UtcNow;

        public void Renew(int days)
        {
            Expires = DateTime.UtcNow.AddDays(days);
            PaymentComplete = true;
        }
        public bool IsCancelled {get; set; }
        public DateTime? ExpiryNotificationSentAt { get; set; }

    }
}
