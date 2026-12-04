using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Services;

namespace NewsFlow.Controllers
{
    public class SearchResultItem
    {
        public int Id { get; set; }
        public string Headline { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string ContentSummary { get; set; } = string.Empty;
        public DateTime DateStamp { get; set; }
    }

    public class SearchViewModel
    {
        public string Query { get; set; } = string.Empty;
        public List<SearchResultItem> Results { get; set; } = new();
        public bool ArchivedHidden { get; set; }
    }

    public class SearchController : Controller
    {
        
        private const string PublishedStatus = "Published";

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;



        public SearchController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? q)
        {
            q = q?.Trim() ?? string.Empty;
            var model = new SearchViewModel { Query = q };

            if (q.Length < 2)
                return View(model);
            var hasAccess = await HasArchiveAccess();

            model.Results = await ArticleSearch.Search(_context.Articles, q, hasAccess)

                .Take(20)
                 .Select(a => new SearchResultItem
     {
         Id = a.Id,
         Headline = a.Headline,
         Slug = a.Slug,
         ContentSummary = a.ContentSummary,
         DateStamp = a.DateStamp
     })
     .ToListAsync();
            if (!hasAccess)
            {
                model.ArchivedHidden = await ArticleSearch
                    .Search(_context.Articles, q, true)
                    .AnyAsync(a => a.IsArchived);
            }

            return View(model);
        }
        private async Task<bool> HasArchiveAccess()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return false;

            var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionType)
                .FirstOrDefaultAsync(s =>
                    s.UserId == user.Id &&
                    s.PaymentComplete &&
                    s.Expires > DateTime.UtcNow);

            if (subscription == null)
                return false;

            return subscription.SubscriptionType.HasPremiumAccess;
        }
    }
}