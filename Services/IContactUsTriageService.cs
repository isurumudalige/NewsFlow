using NewsFlow.Models;

namespace NewsFlow.Services
{
    public record TriageResult(string Category, string Priority, string DraftReply);

    public interface IContactUsTriageService
    {
        Task<TriageResult> TriageAsync(ContactUs message, CancellationToken ct = default);
    }
}