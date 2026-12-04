using NewsFlow.Data;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using NewsFlow.Models.ViewModels;

namespace NewsFlow.Services
{
    public class WriterService : IWriterService
    {
        private readonly ApplicationDbContext _context;

        public WriterService(ApplicationDbContext context)
        {
            _context = context;
        }



        // public async Task<bool> CreateArticleAsync(CreateArticleVM model, string writerId)
        public async Task<int> CreateArticleAsync(CreateArticleVM model, string writerId)
        {
            var article = new Article
            {
                Headline = model.Headline,
                Content = model.Content,
                ContentSummary = model.ContentSummary,
                CategoryId = model.CategoryId,
                ImageUrl = model.ImageUrl,  
                Status = "Draft",
                WriterId = writerId,
                IsEditorsChoice = false,
                DateStamp = DateTime.UtcNow,
                Slug = GenerateSlug(model.Headline)
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            //return true;
            return article.Id;

        }


        public List<Category> GetCategories()
        {
            return _context.Categories.ToList();
        }



        private string GenerateSlug(string title)
        {
            return title
                .ToLower()
                .Replace(" ", "-")
                .Replace(".", "")
                .Replace(",", "")
                .Replace(":", "")
                .Replace(";", "")
                .Replace("?", "")
                .Replace("!", "")
                .Replace("/", "")
                .Replace("\\", "");
        }



        public async Task<bool> MarkAsPendingReviewAsync(CreateArticleVM model, string writerId)
        {
            var article = _context.Articles
                .FirstOrDefault(a => a.WriterId == writerId && a.Id == model.Id);

            if (article == null)
                return false;

            article.Status = "PendingReview";

            await _context.SaveChangesAsync();
            return true;
        }


    }
}

