using NewsFlow.Models;

namespace NewsFlow.Services
{
    public class FakeContactUsTriageService : IContactUsTriageService
    {
        public Task<TriageResult> TriageAsync(ContactUs message, CancellationToken ct = default)
        {
            var text = $"{message.Title} {message.Description}".ToLowerInvariant();

            var category = text.Contains("subscription") ? "Subscription"
                         : text.Contains("complaint") ? "Complaint"
                         : "General";

            var draft = $"Hello {message.Name}, thank you for contacting NewsFlow. " +
                        $"We received your message about \"{message.Title}\" and will get back to you soon.";

            return Task.FromResult(new TriageResult(category, "Normal", draft));
        }
    }
}
