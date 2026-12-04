using NewsFlow.Models.DTOs;

namespace NewsFlow.Interfaces
{
    public interface IExternalNewsService
    {
        Task<List<NewsArticleDto>> SearchAsync(string query);
    }
}
