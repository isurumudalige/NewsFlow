using NewsFlow.Data;
using NewsFlow.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsFlow.Interfaces
{
    public interface IArticleService
    {
        Task<Article?> GetArticleDetailsAsync(int Id);
        Task<int> IncrementArticleViewsAsync(int Id);
        Task<int> LikeArticleAsync(int Id);
        Task<IEnumerable<Article>> GetMostPopularArticleAsync(int count = 4);
        Task<IEnumerable<Article>> GetLatestNewsArticleAsync(int count=4);
        Task<List<Article>> GetEditorsChoiceAsync(int count=5);

    }
    public class ArticleService : IArticleService
    {
        private readonly ApplicationDbContext _db;
        public ArticleService(ApplicationDbContext db) => _db = db;
        public async Task<Article?> GetArticleDetailsAsync(int Id)
        {
            var article = await _db.Articles
                .Include(a => a.Category)
                .FirstOrDefaultAsync(a => a.Id == Id && !a.IsArchived);
            if (article == null)
                return null;
            return new Article
            {
                Id = article.Id,
                Headline = article.Headline,
                Content = article.Content,
                ImageUrl = article.ImageUrl,
                CategoryId = article.CategoryId,
                DateStamp = article.DateStamp,
                Views = article.Views,
                Likes = article.Likes
            };
        }
        public async Task<int> IncrementArticleViewsAsync(int Id)
        {
            var article = await _db.Articles.FindAsync(Id);
            if (article == null)
                return 0;
            article.Views++;
            await _db.SaveChangesAsync();
            return article.Views;
        }
        public async Task<int> LikeArticleAsync(int Id)
        {
            var article = await _db.Articles.FindAsync(Id);
            if (article == null)
                return 0;
            article.Likes++;
            await _db.SaveChangesAsync();
            return article.Likes;
        }
        public async Task<IEnumerable<Article>> GetMostPopularArticleAsync(int count =4)
        {
           
            {
                return await _db.Articles
                    .Where(a=> a.Status=="Published")
            .OrderByDescending(a => a.Views + a.Likes)
            .Take(count)
            .ToListAsync();

            }
        }
        public async Task<IEnumerable<Article>> GetLatestNewsArticleAsync(int count=4)
        {
           
            {
                //var latestheadlines = DateTime.UtcNow.Date;

                     return await _db.Articles
                    .Where(a => a.Status == "Published")
                    .OrderByDescending(a => a.DateStamp)
                    .Take(count)
                    .ToListAsync();

            }

        }
        public async Task<List<Article>> GetEditorsChoiceAsync(int count=5)
        {
            return await _db.Articles
                .Where(a => a.IsEditorsChoice && a.Status == "Published")
                .OrderByDescending(a => a.DateStamp)
                .Take(count)
                .ToListAsync();
        }
    }
}


