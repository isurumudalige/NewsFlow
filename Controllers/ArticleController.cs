using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Interfaces;
using NewsFlow.Models;
using NewsFlow.Services;
using Microsoft.AspNetCore.Authorization;

namespace NewsFlow.Controllers
{
    public class ArticleController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IArticleService _articleService;
        private readonly ITextToSpeechService _ttsService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAiSummaryService _aiSummaryService;


        public ArticleController(IArticleService articleSrvice, ApplicationDbContext context, UserManager<ApplicationUser> userManager, ITextToSpeechService ttsService, IAiSummaryService aiSummaryService)
        {
            
            _articleService= articleSrvice;
            _context = context;
            _userManager = userManager;
            _ttsService = ttsService;
            _aiSummaryService = aiSummaryService;
        }

        public async Task<IActionResult> Details(int id)
        {
            var article = await _context.Articles
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null)
                return NotFound();

            ViewBag.HasSubscription = await HasActiveSubscription();

            return View(article);
        }
        [HttpGet("/article/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            if (string.IsNullOrEmpty(slug))
            {
                return NotFound();
            }

            var article = await _context.Articles
                  .Include(a => a.Category)
                  .Include(a => a.Comments)
                  .ThenInclude(c => c.User)
                  .FirstOrDefaultAsync(a =>
                     a.Slug == slug &&
                     !a.IsArchived);

            if (article == null)
            {
                return NotFound();
            }

           

            ViewBag.HasSubscription = await HasActiveSubscription();
            ViewBag.HasPremiumAccess = await HasPremiumAccess();

            article.Views++;

            await _context.SaveChangesAsync();

            return View(article);
        }
        private async Task<bool> HasActiveSubscription()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return false;

            return await _context.Subscriptions
                .AnyAsync(s =>
                s.UserId == user.Id &&
                s.PaymentComplete &&
                s.Expires > DateTime.UtcNow);
        }
        private async Task<bool> HasPremiumAccess()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return false;

            var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionType)
                .FirstOrDefaultAsync(s =>
                    s.UserId == user.Id &&
                    s.PaymentComplete &&                    
                    s.Expires > DateTime.UtcNow &&
                    s.SubscriptionType.HasPremiumAccess);

            if (subscription == null)
                return false;

            return subscription.SubscriptionType.HasPremiumAccess;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>IncrementArticleViews(int Id)
        {
            var newViewCount = await _articleService.IncrementArticleViewsAsync(Id);
            if (newViewCount == 0)
                return NotFound();
            return Json(new { views = newViewCount });

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Like (int Id)
        {
            var newLikeCount = await _articleService.LikeArticleAsync(Id);
            if (newLikeCount == 0)
                return NotFound();
            return Json(new { likes = newLikeCount });

        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int articleId, string text)
        {
            var article = await _context.Articles.FirstOrDefaultAsync(a => a.Id == articleId);
            if (article == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            if (!string.IsNullOrWhiteSpace(text) && text.Length <= 1000)
            {
                _context.Comments.Add(new Comment
                {
                    ArticleId = articleId,
                    UserId = user.Id,
                    Text = text.Trim()
                });
                await _context.SaveChangesAsync();
            }

            return LocalRedirect($"/article/{article.Slug}");
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteComment(int commentId)
        {
            var comment = await _context.Comments
                .Include(c => c.Article)
                .FirstOrDefaultAsync(c => c.Id == commentId);

            if (comment == null)
                return NotFound();

            var slug = comment.Article.Slug;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            return LocalRedirect($"/article/{slug}");
        }
        //public async Task<IActionResult> LatestNews()
        //{  
        //    var articles = await _articleService.GetLatestNewsArticleAsync( );
        //    return PartialView("_LatestHeadlinesPartial", articles);
        //}

        //public async Task<IActionResult> EditorsChoiceNews(int count = 5)
        //{
        //    var articles = await _articleService.GetEditorsChoiceAsync(5);
        //    return PartialView("_EditorsChoicePartial", articles);
        //}
        public async Task<IActionResult> Category(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Articles)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) 
                return NotFound();

            return View(category);
        }




        //speech
        [HttpGet]
        public async Task<IActionResult> ReadArticle(int id)
        {
            try
            {
                var article = await _articleService.GetArticleDetailsAsync(id);

                if (article == null)
                    return NotFound();

                var hasPremiumAccess = await HasPremiumAccess();

                if (article.IsPremium && !hasPremiumAccess)
                    return Unauthorized();

                var audio = await _ttsService.GenerateSpeechAsync(article.Content);

                return File(audio, "audio/mpeg");
            }

            catch (Exception ex)
            {
                return Content(
                    $"ERROR: {ex.Message}\n\n{ex.StackTrace}"
                );
            }

        }


        //summerize
        [HttpPost]
        public async Task<IActionResult> Summarize(int id)
        {
            var article = await _articleService.GetArticleDetailsAsync(id);

            if (article == null)
                return NotFound();

            var result = await _aiSummaryService.GenerateSummaryAsync( article.Content);

            return Json(result);
        }

    }
}



