using NewsFlow.Models;

namespace NewsFlow.Interfaces
{
    public interface ISearchHistoryService
    {
        Task SaveSearchAsync(string query);

        Task<List<SearchHistory>> GetTopSearchesAsync(int count = 10);
    }
}
