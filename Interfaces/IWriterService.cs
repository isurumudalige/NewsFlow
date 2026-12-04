using NewsFlow.Models;
using NewsFlow.Models.ViewModels;

namespace NewsFlow.Interfaces
{
    public interface IWriterService
    {
        //Task<bool> CreateArticleAsync(CreateArticleVM model, string writerId);
        Task<int> CreateArticleAsync(CreateArticleVM model, string writerId);
        List<Category> GetCategories();
        Task<bool> MarkAsPendingReviewAsync(CreateArticleVM model, string writerId);
    }
}
