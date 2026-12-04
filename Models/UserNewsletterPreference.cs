using NewsFlow.Data;

namespace NewsFlow.Models
{
    public class UserNewsletterPreference
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public ApplicationUser? User { get; set; }

        public Category? Category { get; set; }
    }
}
