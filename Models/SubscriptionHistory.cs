using NewsFlow.Data;

namespace NewsFlow.Models
{
    public class SubscriptionHistory
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string PlanName { get; set; } =string.Empty;
        public decimal Price { get; set; }

        public string Action { get; set; } = string.Empty;
        public DateTime ActionDate { get; set; }

    }
}
