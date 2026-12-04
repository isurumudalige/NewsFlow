using NewsFlow.Models.DTOs;

namespace NewsFlow.Interfaces
{
    public interface IAiSummaryService
    {
        Task<ArticleSummaryDto> GenerateSummaryAsync(string articleContent);
    }
}
